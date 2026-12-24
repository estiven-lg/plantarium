using Plantarium.Modules.Plants.Application.DTOs;
using Plantarium.Modules.Plants.Domain.Entities;
using Plantarium.Modules.Plants.Domain.Interfaces;
using Plantarium.Modules.Shared.Application.Interfaces;
using Plantarium.Modules.Shared.Application.Pagination;

namespace Plantarium.Modules.Plants.Application.Services;

public class PlantService : IPlantService
{
    private readonly IPlantRepository _repository;
    private readonly IImageService _imageService;

    public PlantService(IPlantRepository repository, IImageService imageService)
    {
        _repository = repository;
        _imageService = imageService;
    }

    public async Task<PlantResponseDto> CreateAsync(CreatePlantDto dto)
    {
        await _imageService.ValidateUrlImageAsync(dto.ImageUrl);

        Plant plant = new Plant(
            name: dto.Name,
            scientificName: dto.ScientificName,
            description: dto.Description,
            price: dto.Price,
            imageUrl: dto.ImageUrl
        );

        await _repository.AddAsync(plant);
        await _repository.SaveChangesAsync();

        return MapToResponseDto(plant);
    }

    public async Task DeleteAsync(Guid id)
    {
        Plant? plant = await _repository.GetByIdAsync(id);

        if (plant is null)
        {
            throw new Exception("Plant not found");
        }

        _repository.Delete(plant);
        await _repository.SaveChangesAsync();
    }

    public async Task<List<PlantResponseDto>> GetAllAsync()
    {
        List<Plant> plants = await _repository.GetAllAsync();

        return plants.Select(MapToResponseDto).ToList();
    }

    public async Task<IEnumerable<PlantSlimDto>> GetAllSlimAsync(
        string? search = null,
        int? limit = null,
        CancellationToken cancellationToken = default
    )
    {
        var plants = await _repository.GetAllSlimAsync(search, limit, cancellationToken);

        return plants.Select(p => new PlantSlimDto
        {
            Id = p.Id,
            Name = p.Name,
        });
    }

    public async Task<PagedResult<PlantResponseDto>> GetPaginatedAsync(
        QueryParams queryParams,
        CancellationToken cancellationToken = default
    )
    {
        var plants = await _repository.GetPaginatedAsync(queryParams, cancellationToken);

        var totalCount = await _repository.CountAsync(queryParams.Search, cancellationToken);

        return new PagedResult<PlantResponseDto>(
            plants.Select(MapToResponseDto).ToList(),
            totalCount,
            queryParams.PageNumber,
            queryParams.PageSize
        );
    }

    public async Task<PlantResponseDto?> GetByIdAsync(Guid id)
    {
        Plant? plant = await _repository.GetByIdAsync(id);

        if (plant is null)
        {
            return null;
        }

        return MapToResponseDto(plant);
    }

    public async Task<PlantResponseDto?> UpdateAsync(Guid id, UpdatePlantDto dto)
    {
        Plant? plant = await _repository.GetByIdAsync(id);

        if (plant is null)
        {
            throw new Exception("Plant not found");
        }

        await _imageService.ValidateUrlImageAsync(dto.ImageUrl);

        if (dto.Price.HasValue)
        {
            plant.Price = dto.Price.Value;
        }

        if (dto.Stock.HasValue)
        {
            plant.Stock = dto.Stock.Value;
        }

        plant.ImageUrl = dto.ImageUrl;

        _repository.Update(plant);
        await _repository.SaveChangesAsync();

        return MapToResponseDto(plant);
    }

    private static PlantResponseDto MapToResponseDto(Plant plant) =>
        new()
        {
            Id = plant.Id,
            Name = plant.Name,
            ScientificName = plant.ScientificName,
            Description = plant.Description,
            Price = plant.Price,
            Stock = plant.Stock,
            CreatedAt = plant.CreatedAt,
            ImageUrl = plant.ImageUrl ?? string.Empty,
        };
}
