using Plantarium.Modules.Plants.Domain.Entities;
using Plantarium.Modules.Shared.Application.Pagination;

namespace Plantarium.Modules.Plants.Domain.Interfaces;

public interface IPlantRepository
{
    Task<List<Plant>> GetAllAsync();
    Task<IEnumerable<Plant>> GetAllSlimAsync(string? search = null, int? limit = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<Plant>> GetPaginatedAsync(QueryParams queryParams, CancellationToken cancellationToken = default);
    Task<Plant?> GetByIdAsync(Guid id);
    Task AddAsync(Plant plant);
    void Update(Plant plant);
    void Delete(Plant plant);
    Task SaveChangesAsync();
    Task<int> CountAsync(string? search = null, CancellationToken cancellationToken = default);
}