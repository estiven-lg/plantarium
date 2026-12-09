using Moq;

using Plantarium.Modules.Fruits.Domain.Entities;
using Plantarium.Modules.Fruits.Domain.Interfaces;
using Plantarium.Modules.Shared.Application.Interfaces;

namespace Plantarium.Modules.Fruits.Application;

public class FruitServiceTests
{
    private readonly Mock<IFruitRepository> _fruitRepositoryMock;
    private readonly Mock<IImageService> _imageServiceMock;
    private readonly FruitService _sut;

    public FruitServiceTests()
    {
        _fruitRepositoryMock = new Mock<IFruitRepository>();
        _imageServiceMock = new Mock<IImageService>();
        _sut = new FruitService(_fruitRepositoryMock.Object, _imageServiceMock.Object);
    }

    [Fact]
    public async Task createFruit_ShouldCallRepositoryAddAsync_WhenValidFruit()
    {
        // Arrange
        var name = "Apple";
        var scientificName = "Malus domestica";
        var description = "A sweet, edible fruit produced by an apple tree.";
        var price = 1.99m;
        var stockQuantity = 100;
        var imageUrl = "https://example.com/apple.jpg";

        var fruitDto = new CreateFruitDto
        {
            Name = name,
            ScientificName = scientificName,
            Description = description,
            Price = price,
            Stock = stockQuantity,
            ImageUrl = imageUrl,
        };

        // Act
        var createdFruit = await _sut.CreateAsync(fruitDto);

        // Assert
        Assert.NotNull(createdFruit);
        Assert.Equal(name, createdFruit.Name);
        Assert.Equal(scientificName, createdFruit.ScientificName);
        Assert.Equal(description, createdFruit.Description);
        Assert.Equal(price, createdFruit.Price);
        Assert.Equal(stockQuantity, createdFruit.Stock);
        Assert.Equal(imageUrl, createdFruit.ImageUrl);

        // Verify that validateUrlImageAsync was called with the correct image URL and that the repository's AddAsync method was called once
        _imageServiceMock.Verify(service => service.ValidateUrlImageAsync(imageUrl), Times.Once);
        _fruitRepositoryMock.Verify(repo => repo.AddAsync(It.IsAny<Fruit>()), Times.Once);
        _fruitRepositoryMock.Verify(repo => repo.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldNotPersist_WhenImageUrlValidationFails()
    {
        // Arrange
        var dto = new CreateFruitDto
        {
            Name = "Apple",
            ScientificName = "Malus domestica",
            Description = "Sweet fruit",
            Price = 1.99m,
            Stock = 10,
            ImageUrl = "invalid-url",
        };

        _imageServiceMock
            .Setup(s => s.ValidateUrlImageAsync(dto.ImageUrl))
            .ThrowsAsync(new ArgumentException("Invalid URL"));

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(dto));
        _fruitRepositoryMock.Verify(repo => repo.AddAsync(It.IsAny<Fruit>()), Times.Never);
        _fruitRepositoryMock.Verify(repo => repo.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnMappedFruits_WhenFruitsExist()
    {
        // Arrange
        var fruits = new List<Fruit>
        {
            new("Apple", "Malus domestica", "Sweet fruit", 1.99m, 50, "https://example.com/apple.jpg"),
            new("Mango", "Mangifera indica", "Tropical fruit", 2.50m, 20, null),
        };
        _fruitRepositoryMock.Setup(repo => repo.GetAllAsync()).ReturnsAsync(fruits);

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Apple", result[0].Name);
        Assert.Equal("https://example.com/apple.jpg", result[0].ImageUrl);
        Assert.Equal("Mango", result[1].Name);
        Assert.Equal(string.Empty, result[1].ImageUrl);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnFruitDto_WhenFruitExists()
    {
        // Arrange
        var fruit = new Fruit("Pear", "Pyrus communis", "Juicy fruit", 2.10m, 15, "https://example.com/pear.jpg");
        _fruitRepositoryMock.Setup(repo => repo.GetByIdAsync(fruit.Id)).ReturnsAsync(fruit);

        // Act
        var result = await _sut.GetByIdAsync(fruit.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(fruit.Id, result.Id);
        Assert.Equal(fruit.Name, result.Name);
        Assert.Equal(fruit.Price, result.Price);
        Assert.Equal(fruit.Stock, result.Stock);
        Assert.Equal(fruit.ImageUrl, result.ImageUrl);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenFruitDoesNotExist()
    {
        // Arrange
        var id = Guid.NewGuid();
        _fruitRepositoryMock.Setup(repo => repo.GetByIdAsync(id)).ReturnsAsync((Fruit?)null);

        // Act
        var result = await _sut.GetByIdAsync(id);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnNull_WhenFruitDoesNotExist()
    {
        // Arrange
        var id = Guid.NewGuid();
        var dto = new UpdateFruitDto
        {
            Price = 3.50m,
            Stock = 25,
            ImageUrl = "https://example.com/updated.jpg",
        };
        _fruitRepositoryMock.Setup(repo => repo.GetByIdAsync(id)).ReturnsAsync((Fruit?)null);

        // Act
        var result = await _sut.UpdateAsync(id, dto);

        // Assert
        Assert.Null(result);
        _imageServiceMock.Verify(s => s.ValidateUrlImageAsync(It.IsAny<string?>()), Times.Never);
        _fruitRepositoryMock.Verify(repo => repo.Update(It.IsAny<Fruit>()), Times.Never);
        _fruitRepositoryMock.Verify(repo => repo.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateAndReturnFruit_WhenFruitExists()
    {
        // Arrange
        var fruit = new Fruit("Apple", "Malus domestica", "Sweet fruit", 1.99m, 10, "https://example.com/old.jpg");
        var dto = new UpdateFruitDto
        {
            Price = 2.49m,
            Stock = 30,
            ImageUrl = "https://example.com/new.jpg",
        };
        _fruitRepositoryMock.Setup(repo => repo.GetByIdAsync(fruit.Id)).ReturnsAsync(fruit);

        // Act
        var result = await _sut.UpdateAsync(fruit.Id, dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2.49m, result.Price);
        Assert.Equal(30, result.Stock);
        Assert.Equal("https://example.com/new.jpg", result.ImageUrl);
        _imageServiceMock.Verify(s => s.ValidateUrlImageAsync(dto.ImageUrl), Times.Once);
        _fruitRepositoryMock.Verify(repo => repo.Update(fruit), Times.Once);
        _fruitRepositoryMock.Verify(repo => repo.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteAndSave_WhenFruitExists()
    {
        // Arrange
        var fruit = new Fruit("Apple", "Malus domestica", "Sweet fruit", 1.99m, 10);
        _fruitRepositoryMock.Setup(repo => repo.GetByIdAsync(fruit.Id)).ReturnsAsync(fruit);

        // Act
        await _sut.DeleteAsync(fruit.Id);

        // Assert
        _fruitRepositoryMock.Verify(repo => repo.Delete(fruit), Times.Once);
        _fruitRepositoryMock.Verify(repo => repo.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrowException_WhenFruitDoesNotExist()
    {
        // Arrange
        var id = Guid.NewGuid();
        _fruitRepositoryMock.Setup(repo => repo.GetByIdAsync(id)).ReturnsAsync((Fruit?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => _sut.DeleteAsync(id));
        Assert.Equal("Fruit not found", exception.Message);
        _fruitRepositoryMock.Verify(repo => repo.Delete(It.IsAny<Fruit>()), Times.Never);
        _fruitRepositoryMock.Verify(repo => repo.SaveChangesAsync(), Times.Never);
    }
}