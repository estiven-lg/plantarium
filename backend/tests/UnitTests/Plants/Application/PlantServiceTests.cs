using Moq;
using Plantarium.Modules.Plants.Application.Services;
using Plantarium.Modules.Plants.Domain.Entities;
using Plantarium.Modules.Plants.Domain.Interfaces;
using Plantarium.Modules.Shared.Application.Interfaces;

namespace Plantarium.UnitTests.Plants.Application;

public class PlantServiceTests
{
    private readonly Mock<IPlantRepository> _plantRepositoryMock;
    private readonly Mock<IImageService> _imageServiceMock;
    private readonly PlantService _sut;

    public PlantServiceTests()
    {
        _plantRepositoryMock = new Mock<IPlantRepository>();
        _imageServiceMock = new Mock<IImageService>();
        _sut = new PlantService(_plantRepositoryMock.Object, _imageServiceMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldCallRepositoryAddAsync_WhenValidPlant()
    {
        // Arrange
        var dto = new CreatePlantDto
        {
            Name = "Monstera Deliciosa",
            ScientificName = "Monstera deliciosa",
            Description = "Tropical indoor plant with split leaves.",
            Price = 29.99m,
            ImageUrl = "https://example.com/monstera.jpg",
        };

        // Act
        var result = await _sut.CreateAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(dto.Name, result.Name);
        Assert.Equal(dto.ScientificName, result.ScientificName);
        Assert.Equal(dto.Description, result.Description);
        Assert.Equal(dto.Price, result.Price);
        Assert.Equal(0, result.Stock);
        Assert.Equal(dto.ImageUrl, result.ImageUrl);
        _imageServiceMock.Verify(s => s.ValidateUrlImageAsync(dto.ImageUrl), Times.Once);
        _plantRepositoryMock.Verify(repo => repo.AddAsync(It.IsAny<Plant>()), Times.Once);
        _plantRepositoryMock.Verify(repo => repo.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldNotPersist_WhenImageUrlValidationFails()
    {
        // Arrange
        var dto = new CreatePlantDto
        {
            Name = "Monstera Deliciosa",
            ScientificName = "Monstera deliciosa",
            Description = "Tropical indoor plant.",
            Price = 29.99m,
            ImageUrl = "invalid-url",
        };
        _imageServiceMock
            .Setup(s => s.ValidateUrlImageAsync(dto.ImageUrl))
            .ThrowsAsync(new ArgumentException("Invalid URL"));

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(dto));
        _plantRepositoryMock.Verify(repo => repo.AddAsync(It.IsAny<Plant>()), Times.Never);
        _plantRepositoryMock.Verify(repo => repo.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnMappedPlants_WhenPlantsExist()
    {
        // Arrange
        var plants = new List<Plant>
        {
            new("Monstera", "Monstera deliciosa", "Tropical plant", 29.99m, "https://example.com/monstera.jpg"),
            new("Snake Plant", "Dracaena trifasciata", "Indoor plant", 19.50m, null),
        };
        _plantRepositoryMock.Setup(repo => repo.GetAllAsync()).ReturnsAsync(plants);

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Monstera", result[0].Name);
        Assert.Equal("https://example.com/monstera.jpg", result[0].ImageUrl);
        Assert.Equal("Snake Plant", result[1].Name);
        Assert.Equal(string.Empty, result[1].ImageUrl);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnPlantDto_WhenPlantExists()
    {
        // Arrange
        var plant = new Plant("Fern", "Nephrolepis exaltata", "Boston fern.", 15.00m, "https://example.com/fern.jpg");
        _plantRepositoryMock.Setup(repo => repo.GetByIdAsync(plant.Id)).ReturnsAsync(plant);

        // Act
        var result = await _sut.GetByIdAsync(plant.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(plant.Id, result.Id);
        Assert.Equal(plant.Name, result.Name);
        Assert.Equal(plant.ScientificName, result.ScientificName);
        Assert.Equal(plant.Price, result.Price);
        Assert.Equal(plant.ImageUrl, result.ImageUrl);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenPlantDoesNotExist()
    {
        // Arrange
        var id = Guid.NewGuid();
        _plantRepositoryMock.Setup(repo => repo.GetByIdAsync(id)).ReturnsAsync((Plant?)null);

        // Act
        var result = await _sut.GetByIdAsync(id);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowException_WhenPlantDoesNotExist()
    {
        // Arrange
        var id = Guid.NewGuid();
        var dto = new UpdatePlantDto
        {
            Price = 35.00m,
            Stock = 5,
            ImageUrl = "https://example.com/updated.jpg",
        };
        _plantRepositoryMock.Setup(repo => repo.GetByIdAsync(id)).ReturnsAsync((Plant?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => _sut.UpdateAsync(id, dto));
        Assert.Equal("Plant not found", exception.Message);
        _imageServiceMock.Verify(s => s.ValidateUrlImageAsync(It.IsAny<string?>()), Times.Never);
        _plantRepositoryMock.Verify(repo => repo.Update(It.IsAny<Plant>()), Times.Never);
        _plantRepositoryMock.Verify(repo => repo.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateAndReturnPlant_WhenPlantExists()
    {
        // Arrange
        var plant = new Plant("Aloe", "Aloe vera", "Succulent.", 12.00m, "https://example.com/old.jpg");
        var dto = new UpdatePlantDto
        {
            Price = 14.99m,
            Stock = 8,
            ImageUrl = "https://example.com/new.jpg",
        };
        _plantRepositoryMock.Setup(repo => repo.GetByIdAsync(plant.Id)).ReturnsAsync(plant);

        // Act
        var result = await _sut.UpdateAsync(plant.Id, dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(14.99m, result.Price);
        Assert.Equal(8, result.Stock);
        Assert.Equal("https://example.com/new.jpg", result.ImageUrl);
        _imageServiceMock.Verify(s => s.ValidateUrlImageAsync(dto.ImageUrl), Times.Once);
        _plantRepositoryMock.Verify(repo => repo.Update(plant), Times.Once);
        _plantRepositoryMock.Verify(repo => repo.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldPreservePriceAndStock_WhenOptionalFieldsAreNull()
    {
        // Arrange
        var plant = new Plant("Aloe", "Aloe vera", "Succulent.", 12.00m, "https://example.com/old.jpg");
        plant.Stock = 7;
        var dto = new UpdatePlantDto
        {
            Price = null,
            Stock = null,
            ImageUrl = "https://example.com/new.jpg",
        };
        _plantRepositoryMock.Setup(repo => repo.GetByIdAsync(plant.Id)).ReturnsAsync(plant);

        // Act
        var result = await _sut.UpdateAsync(plant.Id, dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(12.00m, result.Price);
        Assert.Equal(7, result.Stock);
        Assert.Equal("https://example.com/new.jpg", result.ImageUrl);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteAndSave_WhenPlantExists()
    {
        // Arrange
        var plant = new Plant("Aloe", "Aloe vera", "Succulent.", 12.00m);
        _plantRepositoryMock.Setup(repo => repo.GetByIdAsync(plant.Id)).ReturnsAsync(plant);

        // Act
        await _sut.DeleteAsync(plant.Id);

        // Assert
        _plantRepositoryMock.Verify(repo => repo.Delete(plant), Times.Once);
        _plantRepositoryMock.Verify(repo => repo.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrowException_WhenPlantDoesNotExist()
    {
        // Arrange
        var id = Guid.NewGuid();
        _plantRepositoryMock.Setup(repo => repo.GetByIdAsync(id)).ReturnsAsync((Plant?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => _sut.DeleteAsync(id));
        Assert.Equal("Plant not found", exception.Message);
        _plantRepositoryMock.Verify(repo => repo.Delete(It.IsAny<Plant>()), Times.Never);
        _plantRepositoryMock.Verify(repo => repo.SaveChangesAsync(), Times.Never);
    }
}
