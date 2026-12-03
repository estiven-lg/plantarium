using Moq;
using Plantarium.Modules.Seeds.Application.DTOs;
using Plantarium.Modules.Seeds.Application.Services;
using Plantarium.Modules.Seeds.Domain.Entities;
using Plantarium.Modules.Seeds.Domain.Interfaces;
using Plantarium.Modules.Shared.Application.Interfaces;

namespace Plantarium.UnitTests.Seeds.Application;

public class SeedServiceTests
{
    private readonly Mock<ISeedRepository> _seedRepositoryMock;
    private readonly Mock<IImageService> _imageServiceMock;
    private readonly SeedService _sut;

    public SeedServiceTests()
    {
        _seedRepositoryMock = new Mock<ISeedRepository>();
        _imageServiceMock = new Mock<IImageService>();
        _sut = new SeedService(_seedRepositoryMock.Object, _imageServiceMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldCallRepositoryAddAsync_WhenValidSeed()
    {
        // Arrange
        var dto = new CreateSeedDto
        {
            Name = "Tomato Seed",
            Description = "Heirloom tomato seeds.",
            ImageUrl = "https://example.com/tomato-seed.jpg",
        };
        var cancellationToken = CancellationToken.None;

        // Act
        var result = await _sut.CreateAsync(dto, cancellationToken);

        // Assert
        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(dto.Name, result.Name);
        Assert.Equal(dto.Description, result.Description);
        Assert.Equal(dto.ImageUrl, result.ImageUrl);
        _imageServiceMock.Verify(s => s.ValidateUrlImageAsync(dto.ImageUrl, cancellationToken), Times.Once);
        _seedRepositoryMock.Verify(repo => repo.AddAsync(It.IsAny<Seed>(), cancellationToken), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldNotPersist_WhenImageUrlValidationFails()
    {
        // Arrange
        var dto = new CreateSeedDto
        {
            Name = "Tomato Seed",
            Description = "Heirloom tomato seeds.",
            ImageUrl = "invalid-url",
        };
        _imageServiceMock
            .Setup(s => s.ValidateUrlImageAsync(dto.ImageUrl, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ArgumentException("Invalid URL"));

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(dto));
        _seedRepositoryMock.Verify(repo => repo.AddAsync(It.IsAny<Seed>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnMappedSeeds_WhenSeedsExist()
    {
        // Arrange
        var seeds = new List<Seed>
        {
            new("Basil Seed", "Sweet basil seeds.", "https://example.com/basil.jpg"),
            new("Carrot Seed", "Nantes carrot seeds.", null),
        };
        _seedRepositoryMock
            .Setup(repo => repo.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(seeds);

        // Act
        var result = (await _sut.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Basil Seed", result[0].Name);
        Assert.Equal("https://example.com/basil.jpg", result[0].ImageUrl);
        Assert.Equal("Carrot Seed", result[1].Name);
        Assert.Equal(string.Empty, result[1].ImageUrl);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnSeedDto_WhenSeedExists()
    {
        // Arrange
        var seed = new Seed("Basil Seed", "Sweet basil seeds.", "https://example.com/basil.jpg");
        _seedRepositoryMock
            .Setup(repo => repo.GetByIdAsync(seed.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(seed);

        // Act
        var result = await _sut.GetByIdAsync(seed.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(seed.Id, result.Id);
        Assert.Equal(seed.Name, result.Name);
        Assert.Equal(seed.Description, result.Description);
        Assert.Equal(seed.ImageUrl, result.ImageUrl);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenSeedDoesNotExist()
    {
        // Arrange
        var id = Guid.NewGuid();
        _seedRepositoryMock
            .Setup(repo => repo.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Seed?)null);

        // Act
        var result = await _sut.GetByIdAsync(id);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenSeedDoesNotExist()
    {
        // Arrange
        var id = Guid.NewGuid();
        var dto = new UpdateSeedDto
        {
            Name = "Updated Seed",
            Description = "Updated description",
            ImageUrl = "https://example.com/updated.jpg",
        };
        _seedRepositoryMock
            .Setup(repo => repo.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Seed?)null);

        // Act
        var result = await _sut.UpdateAsync(id, dto);

        // Assert
        Assert.False(result);
        _imageServiceMock.Verify(s => s.ValidateUrlImageAsync(It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Never);
        _seedRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<Seed>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateAndReturnTrue_WhenSeedExists()
    {
        // Arrange
        var seed = new Seed("Old Seed", "Old description", "https://example.com/old.jpg");
        var previousUpdatedAt = seed.UpdatedAt;
        var dto = new UpdateSeedDto
        {
            Name = "New Seed",
            Description = "New description",
            ImageUrl = "https://example.com/new.jpg",
        };
        _seedRepositoryMock
            .Setup(repo => repo.GetByIdAsync(seed.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(seed);

        // Act
        var result = await _sut.UpdateAsync(seed.Id, dto);

        // Assert
        Assert.True(result);
        Assert.Equal(dto.Name, seed.Name);
        Assert.Equal(dto.Description, seed.Description);
        Assert.Equal(dto.ImageUrl, seed.ImageUrl);
        Assert.True(seed.UpdatedAt >= previousUpdatedAt);
        _imageServiceMock.Verify(s => s.ValidateUrlImageAsync(dto.ImageUrl, It.IsAny<CancellationToken>()), Times.Once);
        _seedRepositoryMock.Verify(repo => repo.UpdateAsync(seed, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenSeedDoesNotExist()
    {
        // Arrange
        var id = Guid.NewGuid();
        _seedRepositoryMock
            .Setup(repo => repo.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Seed?)null);

        // Act
        var result = await _sut.DeleteAsync(id);

        // Assert
        Assert.False(result);
        _seedRepositoryMock.Verify(repo => repo.DeleteAsync(It.IsAny<Seed>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteAndReturnTrue_WhenSeedExists()
    {
        // Arrange
        var seed = new Seed("Basil Seed", "Sweet basil seeds.");
        _seedRepositoryMock
            .Setup(repo => repo.GetByIdAsync(seed.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(seed);

        // Act
        var result = await _sut.DeleteAsync(seed.Id);

        // Assert
        Assert.True(result);
        _seedRepositoryMock.Verify(repo => repo.DeleteAsync(seed, It.IsAny<CancellationToken>()), Times.Once);
    }
}
