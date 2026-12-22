using Microsoft.EntityFrameworkCore;
using Plantarium.Modules.Plants.Domain.Entities;
using Plantarium.Modules.Plants.Domain.Interfaces;
using Plantarium.Modules.Plants.Infrastructure.Persistence;
using Plantarium.Modules.Shared.Application.Pagination;

namespace Plantarium.Modules.Plants.Infrastructure.Persistence.Repositories;

public class PlantRepository : IPlantRepository
{
    private readonly PlantDbContext _context;

    public PlantRepository(PlantDbContext context)
    {
        _context = context;
    }

    public Task AddAsync(Plant plant)
    {
        return _context.Plants.AddAsync(plant).AsTask();
    }

    public void Delete(Plant plant)
    {
        _context.Plants.Remove(plant);
    }

    public Task<List<Plant>> GetAllAsync()
    {
        return _context.Plants.ToListAsync();
    }

    public async Task<IEnumerable<Plant>> GetAllSlimAsync(
        string? search = null,
        int? limit = null,
        CancellationToken cancellationToken = default
    )
    {
        var query = ApplySearch(_context.Plants.AsNoTracking(), search);

        if (limit is > 0)
        {
            query = query.Take(limit.Value);
        }

        return await query.ToListAsync(cancellationToken);
    }

    private static readonly Dictionary<
        string,
        Func<IQueryable<Plant>, bool, IOrderedQueryable<Plant>>
    > SortMappings = new()
    {
        ["name"] = (q, desc) => desc ? q.OrderByDescending(p => p.Name) : q.OrderBy(p => p.Name),
        ["scientificname"] = (q, desc) =>
            desc ? q.OrderByDescending(p => p.ScientificName) : q.OrderBy(p => p.ScientificName),
        ["price"] = (q, desc) => desc ? q.OrderByDescending(p => p.Price) : q.OrderBy(p => p.Price),
        ["stock"] = (q, desc) => desc ? q.OrderByDescending(p => p.Stock) : q.OrderBy(p => p.Stock),
        ["createdat"] = (q, desc) =>
            desc ? q.OrderByDescending(p => p.CreatedAt) : q.OrderBy(p => p.CreatedAt),
    };

    private static IQueryable<Plant> ApplySearch(IQueryable<Plant> query, string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return query;
        }

        var term = search.Trim().ToLower();
        return query.Where(p =>
            p.Name.ToLower().Contains(term)
            || p.ScientificName.ToLower().Contains(term)
            || p.Description.ToLower().Contains(term)
        );
    }

    public async Task<IEnumerable<Plant>> GetPaginatedAsync(
        QueryParams queryParams,
        CancellationToken cancellationToken = default
    )
    {
        var query = ApplySearch(_context.Plants.AsNoTracking(), queryParams.Search);

        return await query
            .ApplySort(queryParams.Sort, SortMappings, q => q.OrderBy(p => p.Id))
            .ApplyPagination(queryParams)
            .ToListAsync(cancellationToken);
    }

    public Task<Plant?> GetByIdAsync(Guid id)
    {
        return _context.Plants.FirstOrDefaultAsync(p => p.Id == id);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public void Update(Plant plant)
    {
        _context.Plants.Update(plant);
    }

    public async Task<int> CountAsync(
        string? search = null,
        CancellationToken cancellationToken = default
    )
    {
        return await ApplySearch(_context.Plants.AsNoTracking(), search)
            .CountAsync(cancellationToken);
    }
}
