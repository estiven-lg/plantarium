using Microsoft.EntityFrameworkCore;
using Plantarium.Modules.Seeds.Domain.Entities;
using Plantarium.Modules.Seeds.Domain.Interfaces;
using Plantarium.Modules.Shared.Application.Pagination;

namespace Plantarium.Modules.Seeds.Infrastructure.Persistence.Repositories;

public class SeedsRepository : ISeedRepository
{
    private readonly SeedDbContext _context;

    public SeedsRepository(SeedDbContext context)
    {
        _context = context;
    }

    public async Task<Seed?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Seeds.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IEnumerable<Seed>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Seeds.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Seed>> GetAllSlimAsync(
        string? search = null,
        int? limit = null,
        CancellationToken cancellationToken = default
    )
    {
        var query = ApplySearch(_context.Seeds.AsNoTracking(), search);

        if (limit is > 0)
        {
            query = query.Take(limit.Value);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Seed seed, CancellationToken cancellationToken = default)
    {
        await _context.Seeds.AddAsync(seed, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Seed seed, CancellationToken cancellationToken = default)
    {
        _context.Seeds.Update(seed);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Seed seed, CancellationToken cancellationToken = default)
    {
        _context.Seeds.Remove(seed);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static readonly Dictionary<string, Func<IQueryable<Seed>, bool, IOrderedQueryable<Seed>>> SortMappings = new()
    {
        ["name"] = (q, desc) => desc ? q.OrderByDescending(s => s.Name) : q.OrderBy(s => s.Name),
        ["createdat"] = (q, desc) => desc ? q.OrderByDescending(s => s.CreatedAt) : q.OrderBy(s => s.CreatedAt),
        ["updatedat"] = (q, desc) => desc ? q.OrderByDescending(s => s.UpdatedAt) : q.OrderBy(s => s.UpdatedAt),
    };

    private static IQueryable<Seed> ApplySearch(IQueryable<Seed> query, string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return query;
        }

        var term = search.Trim().ToLower();
        return query.Where(s =>
            s.Name.ToLower().Contains(term) ||
            s.Description.ToLower().Contains(term)
        );
    }

    public async Task<IEnumerable<Seed>> GetPaginatedAsync(
        QueryParams queryParams,
        CancellationToken cancellationToken = default
    )
    {
        var query = ApplySearch(_context.Seeds.AsNoTracking(), queryParams.Search);

        return await query
            .ApplySort(queryParams.Sort, SortMappings, q => q.OrderBy(s => s.Id))
            .ApplyPagination(queryParams)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountAsync(string? search = null, CancellationToken cancellationToken = default)
    {
        return await ApplySearch(_context.Seeds.AsNoTracking(), search)
            .CountAsync(cancellationToken);
    }
}
