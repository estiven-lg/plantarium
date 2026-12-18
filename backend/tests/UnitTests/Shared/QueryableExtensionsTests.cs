using Plantarium.Modules.Shared.Application.Pagination;

namespace Plantarium.UnitTests.Shared;

public class QueryableExtensionsTests
{
    private sealed record TestItem(int Id, string Name, decimal Price);

    private static readonly Dictionary<string, Func<IQueryable<TestItem>, bool, IOrderedQueryable<TestItem>>> SortMappings = new()
    {
        ["name"] = (q, desc) => desc ? q.OrderByDescending(x => x.Name) : q.OrderBy(x => x.Name),
        ["price"] = (q, desc) => desc ? q.OrderByDescending(x => x.Price) : q.OrderBy(x => x.Price),
    };

    [Theory]
    [InlineData(null, "", false)]
    [InlineData("   ", "", false)]
    [InlineData("name", "name", false)]
    [InlineData("Name_asc", "name", false)]
    [InlineData("name:asc", "name", false)]
    [InlineData("+name", "name", false)]
    [InlineData("-name", "name", true)]
    [InlineData("price_desc", "price", true)]
    [InlineData("price:DESC", "price", true)]
    [InlineData("price desc", "price", true)]
    public void ParseSort_ShouldReturnExpectedFieldAndDirection(
        string? input,
        string expectedField,
        bool expectedDescending
    )
    {
        var (field, descending) = QueryableExtensions.ParseSort(input);

        Assert.Equal(expectedField, field);
        Assert.Equal(expectedDescending, descending);
    }

    [Fact]
    public void ApplySort_ShouldUseDefaultSort_WhenSortIsNullOrUnknown()
    {
        var items = new[]
        {
            new TestItem(3, "C", 30m),
            new TestItem(1, "A", 10m),
            new TestItem(2, "B", 20m),
        }.AsQueryable();

        var defaultResult = items.ApplySort(null, SortMappings, q => q.OrderBy(x => x.Id)).ToList();
        var unknownResult = items.ApplySort("unknown", SortMappings, q => q.OrderBy(x => x.Id)).ToList();

        Assert.Equal([1, 2, 3], defaultResult.Select(x => x.Id));
        Assert.Equal([1, 2, 3], unknownResult.Select(x => x.Id));
    }

    [Fact]
    public void ApplySort_ShouldSortDescending_WhenDescendingFormatUsed()
    {
        var items = new[]
        {
            new TestItem(1, "Aloe", 10m),
            new TestItem(2, "Cactus", 30m),
            new TestItem(3, "Basil", 20m),
        }.AsQueryable();

        var result = items.ApplySort("-price", SortMappings, q => q.OrderBy(x => x.Id)).ToList();

        Assert.Equal([2, 3, 1], result.Select(x => x.Id));
    }

    [Fact]
    public void ApplyPagination_ShouldClampInvalidPageNumberAndPageSize()
    {
        var items = Enumerable.Range(1, 15).Select(i => new TestItem(i, $"Item {i}", i)).AsQueryable();
        var queryParams = new QueryParams { PageNumber = 0, PageSize = 0 };

        var result = items.ApplyPagination(queryParams).ToList();

        Assert.Equal(10, result.Count);
        Assert.Equal(1, result[0].Id);
    }
}
