using Plantarium.Modules.Seeds.Domain.Entities;

namespace Plantarium.UnitTests.Seeds.Domain;

public class SeedTests
{
    [Fact]
    public void CreateSeed_ShouldReturnSeedInstance_WhenValidParameters()
    {
        // Arrange
        var name = "Tomato Seed";
        var description = "Heirloom tomato seeds for home gardens.";
        var imageUrl = "https://example.com/tomato-seed.jpg";
        var before = DateTime.UtcNow;

        // Act
        var seed = new Seed(name, description, imageUrl);
        var after = DateTime.UtcNow;

        // Assert
        Assert.NotNull(seed);
        Assert.NotEqual(Guid.Empty, seed.Id);
        Assert.Equal(name, seed.Name);
        Assert.Equal(description, seed.Description);
        Assert.Equal(imageUrl, seed.ImageUrl);
        Assert.Equal(DateTimeKind.Utc, seed.CreatedAt.Kind);
        Assert.Equal(DateTimeKind.Utc, seed.UpdatedAt.Kind);
        Assert.InRange(seed.CreatedAt, before, after);
        Assert.InRange(seed.UpdatedAt, before, after);
    }

    [Fact]
    public void CreateSeed_ShouldSetDefaultImageUrlToNull_WhenImageUrlOmitted()
    {
        // Act
        var seed = new Seed("Basil Seed", "Sweet basil seeds.");

        // Assert
        Assert.NotEqual(Guid.Empty, seed.Id);
        Assert.Null(seed.ImageUrl);
    }

    [Fact]
    public void CreateSeed_ShouldGenerateUniqueIds_WhenCreatingMultipleSeeds()
    {
        // Act
        var first = new Seed("Carrot Seed", "Nantes carrot seeds.");
        var second = new Seed("Lettuce Seed", "Romaine lettuce seeds.");

        // Assert
        Assert.NotEqual(first.Id, second.Id);
    }
}
