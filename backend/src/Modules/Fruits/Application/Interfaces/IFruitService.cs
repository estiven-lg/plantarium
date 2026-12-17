
using Plantarium.Modules.Shared.Application.Pagination;

namespace Plantarium.Modules.Fruits.Application.Interfaces;

public interface IFruitService
{
    Task<List<FruitResponseDto>> GetAllAsync();
    Task<PagedResult<FruitResponseDto>> GetPaginatedAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default);
    Task<FruitResponseDto?> GetByIdAsync(Guid id);
    Task<FruitResponseDto> CreateAsync(CreateFruitDto dto);
    Task<FruitResponseDto?> UpdateAsync(Guid id, UpdateFruitDto dto);
    Task DeleteAsync(Guid id);

}