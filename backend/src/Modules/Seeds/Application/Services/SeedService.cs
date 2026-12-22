using Plantarium.Modules.Seeds.Application.DTOs;
using Plantarium.Modules.Seeds.Application.Interfaces;
using Plantarium.Modules.Seeds.Domain.Entities;
using Plantarium.Modules.Seeds.Domain.Interfaces;
using Plantarium.Modules.Shared.Application.Interfaces;
using Plantarium.Modules.Shared.Application.Pagination;

namespace Plantarium.Modules.Seeds.Application.Services;

public class SeedService : ISeedService
{
    private readonly ISeedRepository _seedRepository;
    private readonly IImageService _imageService;

    public SeedService(ISeedRepository seedRepository, IImageService imageService)
    {
        _seedRepository = seedRepository;
        _imageService = imageService;
    }

    public async Task<SeedResponseDto> CreateAsync(
        CreateSeedDto dto,
        CancellationToken cancellationToken = default
    )
    {
        await _imageService.ValidateUrlImageAsync(dto.ImageUrl, cancellationToken);

        var seed = new Seed(dto.Name, dto.Description, dto.ImageUrl);

        await _seedRepository.AddAsync(seed, cancellationToken);

        return MapToResponseDto(seed);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var seed = await _seedRepository.GetByIdAsync(id, cancellationToken);
        if (seed is null)
        {
            return false;
        }

        await _seedRepository.DeleteAsync(seed, cancellationToken);
        return true;
    }

    public async Task<IEnumerable<SeedResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default
    )
    {
        var seeds = await _seedRepository.GetAllAsync(cancellationToken);

        return seeds.Select(MapToResponseDto);
    }

    public async Task<IEnumerable<SeedSlimDto>> GetAllSlimAsync(
        string? search = null,
        int? limit = null,
        CancellationToken cancellationToken = default
    )
    {
        var seeds = await _seedRepository.GetAllSlimAsync(search, limit, cancellationToken);

        return seeds.Select(s => new SeedSlimDto
        {
            Id = s.Id,
            Name = s.Name,
        });
    }

    public async Task<SeedResponseDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        var seed = await _seedRepository.GetByIdAsync(id, cancellationToken);

        return seed is null ? null : MapToResponseDto(seed);
    }

    public async Task<bool> UpdateAsync(
        Guid id,
        UpdateSeedDto dto,
        CancellationToken cancellationToken = default
    )
    {
        var seed = await _seedRepository.GetByIdAsync(id, cancellationToken);
        if (seed is null)
        {
            return false;
        }

        await _imageService.ValidateUrlImageAsync(dto.ImageUrl, cancellationToken);

        seed.Name = dto.Name;
        seed.Description = dto.Description;
        seed.ImageUrl = dto.ImageUrl;
        seed.UpdatedAt = DateTime.UtcNow;

        await _seedRepository.UpdateAsync(seed, cancellationToken);
        return true;
    }

    private static SeedResponseDto MapToResponseDto(Seed seed) =>
        new()
        {
            Id = seed.Id,
            Name = seed.Name,
            Description = seed.Description,
            ImageUrl = seed.ImageUrl ?? string.Empty,
            CreatedAt = seed.CreatedAt,
            UpdatedAt = seed.UpdatedAt,
        };

    public async Task<PagedResult<SeedResponseDto>> GetPaginatedAsync(
        QueryParams queryParams,
        CancellationToken cancellationToken = default
    )
    {
        var seeds = await _seedRepository.GetPaginatedAsync(queryParams, cancellationToken);

        var totalCount = await _seedRepository.CountAsync(queryParams.Search, cancellationToken);

        return new PagedResult<SeedResponseDto>(
            seeds.Select(MapToResponseDto).ToList(),
            totalCount,
            queryParams.PageNumber,
            queryParams.PageSize
        );
    }
}
