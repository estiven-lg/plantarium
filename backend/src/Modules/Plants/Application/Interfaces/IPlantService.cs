using Plantarium.Modules.Shared.Application.Pagination;

public interface IPlantService
{
    Task<List<PlantResponseDto>> GetAllAsync();
    Task<PagedResult<PlantResponseDto>> GetPaginatedAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default);
    Task<PlantResponseDto?> GetByIdAsync(Guid id);
    Task<PlantResponseDto> CreateAsync(CreatePlantDto dto);
    Task<PlantResponseDto?> UpdateAsync(Guid id, UpdatePlantDto dto);
    Task DeleteAsync(Guid id);
}