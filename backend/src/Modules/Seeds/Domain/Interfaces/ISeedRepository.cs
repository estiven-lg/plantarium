using Plantarium.Modules.Seeds.Domain.Entities;
using Plantarium.Modules.Shared.Application.Pagination;

namespace Plantarium.Modules.Seeds.Domain.Interfaces;

public interface ISeedRepository
{
    Task<Seed?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Seed>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Seed>> GetAllSlimAsync(string? search = null, int? limit = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<Seed>> GetPaginatedAsync(QueryParams queryParams, CancellationToken cancellationToken = default);
    Task AddAsync(Seed seed, CancellationToken cancellationToken = default);
    Task UpdateAsync(Seed seed, CancellationToken cancellationToken = default);
    Task DeleteAsync(Seed seed, CancellationToken cancellationToken = default);
    Task<int> CountAsync(string? search = null, CancellationToken cancellationToken = default);
}