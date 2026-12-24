using Microsoft.EntityFrameworkCore;
using Plantarium.Modules.Fruits.Domain.Entities;
using Plantarium.Modules.Fruits.Domain.Interfaces;
using Plantarium.Modules.Fruits.Infrastructure.Persistence;
using Plantarium.Modules.Shared.Application.Pagination;

namespace Plantarium.Modules.Fruits.Infrastructure.Persistence.Repositories;

public class FruitRepository : IFruitRepository
{
    private readonly FruitDbContext _context;

    public FruitRepository(FruitDbContext context)
    {
        _context = context;
    }

    public async Task<Fruit?> GetByIdAsync(Guid id)
    {
        return await _context.Fruits.FindAsync(id);
    }

    public async Task<List<Fruit>> GetAllAsync()
    {
        return await _context.Fruits.ToListAsync();
    }

    public async Task<IEnumerable<Fruit>> GetAllSlimAsync(
        string? search = null,
        int? limit = null,
        CancellationToken cancellationToken = default
    )
    {
        var query = ApplySearch(_context.Fruits.AsNoTracking(), search);

        if (limit is > 0)
        {
            query = query.Take(limit.Value);
        }

        return await query.ToListAsync(cancellationToken);
    }

    private static readonly Dictionary<string, Func<IQueryable<Fruit>, bool, IOrderedQueryable<Fruit>>> SortMappings = new()
    {
        ["name"] = (q, desc) => desc ? q.OrderByDescending(f => f.Name) : q.OrderBy(f => f.Name),
        ["scientificname"] = (q, desc) => desc ? q.OrderByDescending(f => f.ScientificName) : q.OrderBy(f => f.ScientificName),
        ["price"] = (q, desc) => desc ? q.OrderByDescending(f => f.Price) : q.OrderBy(f => f.Price),
        ["stock"] = (q, desc) => desc ? q.OrderByDescending(f => f.Stock) : q.OrderBy(f => f.Stock),
        ["createdat"] = (q, desc) => desc ? q.OrderByDescending(f => f.CreatedAt) : q.OrderBy(f => f.CreatedAt),
    };

    private static IQueryable<Fruit> ApplySearch(IQueryable<Fruit> query, string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return query;
        }

        var term = search.Trim().ToLower();
        return query.Where(f =>
            f.Name.ToLower().Contains(term) ||
            f.ScientificName.ToLower().Contains(term) ||
            f.Description.ToLower().Contains(term)
        );
    }

    public async Task<IEnumerable<Fruit>> GetPaginatedAsync(
        QueryParams queryParams,
        CancellationToken cancellationToken = default
    )
    {
        var query = ApplySearch(_context.Fruits.AsNoTracking(), queryParams.Search);

        return await query
            .ApplySort(queryParams.Sort, SortMappings, q => q.OrderBy(f => f.Id))
            .ApplyPagination(queryParams)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Fruit fruit)
    {
        await _context.Fruits.AddAsync(fruit);
        await _context.SaveChangesAsync();
    }

    public async Task Update(Fruit fruit)
    {
        _context.Fruits.Update(fruit);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var fruit = await _context.Fruits.FindAsync(id);
        if (fruit != null)
        {
            _context.Fruits.Remove(fruit);
            await _context.SaveChangesAsync();
        }
    }

    public void Delete(Fruit fruit)
    {
        _context.Fruits.Remove(fruit);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public async Task<int> CountAsync(string? search = null, CancellationToken cancellationToken = default)
    {
        return await ApplySearch(_context.Fruits.AsNoTracking(), search)
            .CountAsync(cancellationToken);
    }
}
