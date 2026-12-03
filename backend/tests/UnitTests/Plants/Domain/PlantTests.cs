using Plantarium.Modules.Plants.Domain.Entities;

namespace Plantarium.UnitTests.Plants.Domain;

public class PlantTests
{
    [Fact]
    public void CreatePlant_ShouldReturnPlantInstance_WhenValidParameters()
    {
        // Arrange
        var name = "Monstera Deliciosa";
        var scientificName = "Monstera deliciosa";
        var description = "Tropical indoor plant with split leaves.";
        var price = 29.99m;
        var imageUrl = "https://example.com/monstera.jpg";
        var before = DateTime.UtcNow;

        // Act
        var plant = new Plant(name, scientificName, description, price, imageUrl);
        var after = DateTime.UtcNow;

        // Assert
        Assert.NotNull(plant);
        Assert.NotEqual(Guid.Empty, plant.Id);
        Assert.Equal(name, plant.Name);
        Assert.Equal(scientificName, plant.ScientificName);
        Assert.Equal(description, plant.Description);
        Assert.Equal(price, plant.Price);
        Assert.Equal(0, plant.Stock);
        Assert.Equal(imageUrl, plant.ImageUrl);
        Assert.Equal(DateTimeKind.Utc, plant.CreatedAt.Kind);
        Assert.InRange(plant.CreatedAt, before, after);
    }

    [Fact]
    public void CreatePlant_ShouldSetDefaultImageUrlToNullAndZeroStock_WhenImageUrlOmitted()
    {
        // Act
        var plant = new Plant("Snake Plant", "Dracaena trifasciata", "Low-maintenance indoor plant.", 19.50m);

        // Assert
        Assert.NotEqual(Guid.Empty, plant.Id);
        Assert.Equal(0, plant.Stock);
        Assert.Null(plant.ImageUrl);
    }

    [Fact]
    public void CreatePlant_ShouldGenerateUniqueIds_WhenCreatingMultiplePlants()
    {
        // Act
        var first = new Plant("Fern", "Nephrolepis exaltata", "Boston fern.", 15.00m);
        var second = new Plant("Aloe", "Aloe vera", "Medicinal succulent.", 12.00m);

        // Assert
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void PlantMutableProperties_ShouldAllowUpdatingPriceStockAndImageUrl()
    {
        // Arrange
        var plant = new Plant("Fiddle Leaf Fig", "Ficus lyrata", "Large-leaf indoor tree.", 45.00m);

        // Act
        plant.Price = 49.99m;
        plant.Stock = 12;
        plant.ImageUrl = "https://example.com/ficus.jpg";

        // Assert
        Assert.Equal(49.99m, plant.Price);
        Assert.Equal(12, plant.Stock);
        Assert.Equal("https://example.com/ficus.jpg", plant.ImageUrl);
    }
}
