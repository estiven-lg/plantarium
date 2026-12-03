using Plantarium.Modules.Fruits.Domain.Entities;

using Xunit;

namespace Plantarium.UnitTests.Fruits.Domain;

public class FruitTests
{
    [Fact]
    public void CreateFruit_ShouldReturnFruitInstance_WhenValidParameters()
    {
        // Arrange
        var name = "Apple";
        var scientificName = "Malus domestica";
        var description = "A sweet, edible fruit produced by an apple tree.";
        var price = 1.99m;
        var stockQuantity = 100;
        var imageUrl = "https://example.com/apple.jpg";

        // Act
        var fruit = new Fruit(name, scientificName, description, price, stockQuantity, imageUrl);

        // Assert
        Assert.NotNull(fruit);
        Assert.NotEqual(Guid.Empty, fruit.Id);
        Assert.Equal(name, fruit.Name);
        Assert.Equal(scientificName, fruit.ScientificName);
        Assert.Equal(description, fruit.Description);
        Assert.Equal(price, fruit.Price);
        Assert.Equal(stockQuantity, fruit.Stock);
        Assert.Equal(imageUrl, fruit.ImageUrl);
        Assert.Equal(DateTimeKind.Utc, fruit.CreatedAt.Kind);
    }

    [Fact]
    public void CreateFruit_ShouldSetDefaultImageUrlToNullAndUtcCreatedAt_WhenImageUrlOmitted()
    {
        // Arrange
        var before = DateTime.UtcNow;

        // Act
        var fruit = new Fruit("Mango", "Mangifera indica", "Sweet tropical fruit", 2.50m, 40);
        var after = DateTime.UtcNow;

        // Assert
        Assert.NotEqual(Guid.Empty, fruit.Id);
        Assert.Null(fruit.ImageUrl);
        Assert.InRange(fruit.CreatedAt, before, after);
    }

    [Fact]
    public void CreateFruit_ShouldGenerateUniqueIds_WhenCreatingMultipleFruits()
    {
        // Act
        var first = new Fruit("Apple", "Malus domestica", "Crisp fruit", 1.99m, 10);
        var second = new Fruit("Pear", "Pyrus communis", "Juicy fruit", 2.10m, 15);

        // Assert
        Assert.NotEqual(first.Id, second.Id);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidateUrlImage_ShouldNotThrow_WhenUrlIsNullOrWhitespace(string? url)
    {
        // Act & Assert
        var exception = Record.Exception(() => Fruit.ValidateUrlImage(url));
        Assert.Null(exception);
    }

    [Theory]
    [InlineData("http://example.com/apple.jpg")]
    [InlineData("https://example.com/images/apple.png")]
    public void ValidateUrlImage_ShouldNotThrow_WhenUrlIsValidHttpOrHttps(string url)
    {
        // Act & Assert
        var exception = Record.Exception(() => Fruit.ValidateUrlImage(url));
        Assert.Null(exception);
    }

    [Fact]
    public void ValidateUrlImage_ShouldNotThrow_WhenUrlLengthIsExactly500()
    {
        // Arrange
        const string prefix = "https://example.com/";
        var url = prefix + new string('a', 500 - prefix.Length);

        // Act & Assert
        Assert.Equal(500, url.Length);
        var exception = Record.Exception(() => Fruit.ValidateUrlImage(url));
        Assert.Null(exception);
    }

    [Fact]
    public void ValidateUrlImage_ShouldThrowArgumentException_WhenUrlExceeds500Characters()
    {
        // Arrange
        const string prefix = "https://example.com/";
        var url = prefix + new string('a', 501 - prefix.Length);

        // Act
        var exception = Assert.Throws<ArgumentException>(() => Fruit.ValidateUrlImage(url));

        // Assert
        Assert.Equal("Image URL is too long", exception.Message);
    }

    [Theory]
    [InlineData("not-a-valid-url")]
    [InlineData("/relative/path/apple.jpg")]
    [InlineData("ftp://example.com/apple.jpg")]
    [InlineData("file:///tmp/apple.jpg")]
    public void ValidateUrlImage_ShouldThrowArgumentException_WhenUrlIsNotHttpOrHttps(string url)
    {
        // Act
        var exception = Assert.Throws<ArgumentException>(() => Fruit.ValidateUrlImage(url));

        // Assert
        Assert.Equal("url", exception.ParamName);
        Assert.Contains("HTTP o HTTPS", exception.Message);
    }
}