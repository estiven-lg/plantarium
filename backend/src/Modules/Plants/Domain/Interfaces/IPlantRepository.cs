using Plantarium.Modules.Plants.Domain.Entities;
using Plantarium.Modules.Shared.Application.Pagination;

namespace Plantarium.Modules.Plants.Domain.Interfaces;

public interface IPlantRepository
{
    Task<List<Plant>> GetAllAsync();
    Task<IEnumerable<Plant>> GetPaginatedAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default);
    Task<Plant?> GetByIdAsync(Guid id);
    Task AddAsync(Plant plant);
    void Update(Plant plant);
    void Delete(Plant plant);
    Task SaveChangesAsync();
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}