namespace Plantarium.Modules.Shared.Application.Pagination;

public static class QueryableExtensions
{
    public static (string Field, bool Descending) ParseSort(string? sort)
    {
        if (string.IsNullOrWhiteSpace(sort))
        {
            return (string.Empty, false);
        }

        var trimmed = sort.Trim();

        if (trimmed.StartsWith('-'))
        {
            return (trimmed[1..].Trim().ToLowerInvariant(), true);
        }

        if (trimmed.StartsWith('+'))
        {
            return (trimmed[1..].Trim().ToLowerInvariant(), false);
        }

        var parts = trimmed.Split(['_', ':', ' '], 2, StringSplitOptions.RemoveEmptyEntries);
        var field = parts[0].ToLowerInvariant();
        var descending = parts.Length > 1 && parts[1].Equals("desc", StringComparison.OrdinalIgnoreCase);

        return (field, descending);
    }

    public static IOrderedQueryable<T> ApplySort<T>(
        this IQueryable<T> query,
        string? sort,
        IReadOnlyDictionary<string, Func<IQueryable<T>, bool, IOrderedQueryable<T>>> sortMappings,
        Func<IQueryable<T>, IOrderedQueryable<T>> defaultSort
    )
    {
        var (field, descending) = ParseSort(sort);

        if (!string.IsNullOrEmpty(field) && sortMappings.TryGetValue(field, out var sortFunc))
        {
            return sortFunc(query, descending);
        }

        return defaultSort(query);
    }

    public static IQueryable<T> ApplyPagination<T>(this IQueryable<T> query, QueryParams queryParams)
    {
        var pageNumber = queryParams.PageNumber < 1 ? 1 : queryParams.PageNumber;
        var pageSize = queryParams.PageSize < 1 ? 10 : queryParams.PageSize;

        return query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);
    }
}
