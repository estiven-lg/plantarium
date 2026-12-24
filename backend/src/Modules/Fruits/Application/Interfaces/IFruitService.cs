
using Plantarium.Modules.Fruits.Application.DTOs;
using Plantarium.Modules.Shared.Application.Pagination;

namespace Plantarium.Modules.Fruits.Application.Interfaces;

public interface IFruitService
{
    Task<List<FruitResponseDto>> GetAllAsync();
    Task<IEnumerable<FruitSlimDto>> GetAllSlimAsync(string? search = null, int? limit = null, CancellationToken cancellationToken = default);
    Task<PagedResult<FruitResponseDto>> GetPaginatedAsync(QueryParams queryParams, CancellationToken cancellationToken = default);
    Task<FruitResponseDto?> GetByIdAsync(Guid id);
    Task<FruitResponseDto> CreateAsync(CreateFruitDto dto);
    Task<FruitResponseDto?> UpdateAsync(Guid id, UpdateFruitDto dto);
    Task DeleteAsync(Guid id);

}