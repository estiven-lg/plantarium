using Plantarium.Modules.Fruits.Domain.Entities;
using Plantarium.Modules.Shared.Application.Pagination;

namespace Plantarium.Modules.Fruits.Domain.Interfaces;

public interface IFruitRepository
{
    Task<List<Fruit>> GetAllAsync();
    Task<IEnumerable<Fruit>> GetAllSlimAsync(string? search = null, int? limit = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<Fruit>> GetPaginatedAsync(QueryParams queryParams, CancellationToken cancellationToken = default);
    Task<Fruit?> GetByIdAsync(Guid id);
    Task AddAsync(Fruit fruit);
    Task Update(Fruit fruit);
    void Delete(Fruit fruit);
    Task<int> CountAsync(string? search = null, CancellationToken cancellationToken = default);
    Task SaveChangesAsync();
}