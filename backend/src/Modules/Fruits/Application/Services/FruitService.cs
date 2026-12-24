using Plantarium.Modules.Fruits.Application.DTOs;
using Plantarium.Modules.Fruits.Application.Interfaces;
using Plantarium.Modules.Fruits.Domain.Entities;
using Plantarium.Modules.Fruits.Domain.Interfaces;
using Plantarium.Modules.Shared.Application.Interfaces;
using Plantarium.Modules.Shared.Application.Pagination;

public class FruitService : IFruitService
{
    private readonly IFruitRepository _repository;
    private readonly IImageService _imageService;

    public FruitService(IFruitRepository repository, IImageService imageService)
    {
        _repository = repository;
        _imageService = imageService;
    }

    public async Task<FruitResponseDto> CreateAsync(CreateFruitDto dto)
    {
        Fruit fruit = new Fruit(
            name: dto.Name,
            scientificName: dto.ScientificName,
            description: dto.Description,
            price: dto.Price,
            stock: dto.Stock,
            imageUrl: dto.ImageUrl
        );

        await _imageService.ValidateUrlImageAsync(dto.ImageUrl);

        await _repository.AddAsync(fruit);
        await _repository.SaveChangesAsync();

        return new FruitResponseDto
        {
            Id = fruit.Id,
            Name = fruit.Name,
            ScientificName = fruit.ScientificName,
            Description = fruit.Description,
            Price = fruit.Price,
            Stock = fruit.Stock,
            ImageUrl = fruit.ImageUrl ?? string.Empty
        };
    }

    public Task DeleteAsync(Guid id)
    {
        Fruit? fruit = _repository.GetByIdAsync(id).Result;
        if (fruit is null)
        {
            throw new Exception("Fruit not found");
        }

        _repository.Delete(fruit);
        return _repository.SaveChangesAsync();
    }

    public async Task<List<FruitResponseDto>> GetAllAsync()
    {
        var fruits = await _repository.GetAllAsync();
        return fruits.Select(MapToResponseDto).ToList();
    }

    public async Task<IEnumerable<FruitSlimDto>> GetAllSlimAsync(
        string? search = null,
        int? limit = null,
        CancellationToken cancellationToken = default
    )
    {
        var fruits = await _repository.GetAllSlimAsync(search, limit, cancellationToken);

        return fruits.Select(f => new FruitSlimDto
        {
            Id = f.Id,
            Name = f.Name,
        });
    }

    public async Task<PagedResult<FruitResponseDto>> GetPaginatedAsync(
        QueryParams queryParams,
        CancellationToken cancellationToken = default
    )
    {
        var fruits = await _repository.GetPaginatedAsync(queryParams, cancellationToken);

        var totalCount = await _repository.CountAsync(queryParams.Search, cancellationToken);

        return new PagedResult<FruitResponseDto>(
            fruits.Select(MapToResponseDto).ToList(),
            totalCount,
            queryParams.PageNumber,
            queryParams.PageSize
        );
    }

    private static FruitResponseDto MapToResponseDto(Fruit fruit) =>
        new()
        {
            Id = fruit.Id,
            Name = fruit.Name,
            ScientificName = fruit.ScientificName,
            Description = fruit.Description,
            Price = fruit.Price,
            Stock = fruit.Stock,
            ImageUrl = fruit.ImageUrl ?? string.Empty
        };

    public async Task<FruitResponseDto?> GetByIdAsync(Guid id)
    {
        var fruit = await _repository.GetByIdAsync(id);
        if (fruit is null)
        {
            return null;
        }

        return new FruitResponseDto
        {
            Id = fruit.Id,
            Name = fruit.Name,
            ScientificName = fruit.ScientificName,
            Description = fruit.Description,
            Price = fruit.Price,
            Stock = fruit.Stock,
            ImageUrl = fruit.ImageUrl ?? string.Empty
        };
    }

    public async Task<FruitResponseDto?> UpdateAsync(Guid id, UpdateFruitDto dto)
    {
        var fruit = await _repository.GetByIdAsync(id);
        if (fruit is null)
        {
            return null;
        }

        fruit.Price = dto.Price;
        fruit.Stock = dto.Stock;

        await _imageService.ValidateUrlImageAsync(dto.ImageUrl);

        fruit.ImageUrl = dto.ImageUrl;

        await _repository.Update(fruit);
        await _repository.SaveChangesAsync();

        return new FruitResponseDto
        {
            Id = fruit.Id,
            Name = fruit.Name,
            ScientificName = fruit.ScientificName,
            Description = fruit.Description,
            Price = fruit.Price,
            Stock = fruit.Stock,
            ImageUrl = fruit.ImageUrl ?? string.Empty
        };
    }

}