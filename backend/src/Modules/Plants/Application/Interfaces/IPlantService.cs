using Plantarium.Modules.Plants.Application.DTOs;
using Plantarium.Modules.Shared.Application.Pagination;

public interface IPlantService
{
    Task<List<PlantResponseDto>> GetAllAsync();
    Task<IEnumerable<PlantSlimDto>> GetAllSlimAsync(string? search = null, int? limit = null, CancellationToken cancellationToken = default);
    Task<PagedResult<PlantResponseDto>> GetPaginatedAsync(QueryParams queryParams, CancellationToken cancellationToken = default);
    Task<PlantResponseDto?> GetByIdAsync(Guid id);
    Task<PlantResponseDto> CreateAsync(CreatePlantDto dto);
    Task<PlantResponseDto?> UpdateAsync(Guid id, UpdatePlantDto dto);
    Task DeleteAsync(Guid id);
}