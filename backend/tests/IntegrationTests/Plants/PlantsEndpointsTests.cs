using System.Net;
using System.Net.Http.Json;

namespace IntegrationTests.Plants;

public class PlantsEndpointsTests : IClassFixture<PlantariumWebAppFactory>
{
    private readonly HttpClient _client;

    public PlantsEndpointsTests(PlantariumWebAppFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostPlant_WithValidData_Returns201AndPersistsInPostgres()
    {
        // Arrange
        var newPlant = new CreatePlantDto
        {
            Name = "Monstera Deliciosa",
            ScientificName = "Monstera deliciosa",
            Description = "Planta tropical de interior.",
            Price = 24.99m,
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/plants", newPlant);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<PlantResponseDto>();
        Assert.NotNull(created);
        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal(newPlant.Name, created.Name);
        Assert.Equal(newPlant.ScientificName, created.ScientificName);
        Assert.Equal(newPlant.Price, created.Price);
        Assert.Equal(0, created.Stock);

        var getResponse = await _client.GetAsync($"/api/plants/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task PostPlant_WithInvalidImageUrl_Returns400BadRequest()
    {
        // Arrange
        var newPlant = new CreatePlantDto
        {
            Name = "Helecho",
            ScientificName = "Nephrolepis exaltata",
            Description = "Planta ornamental.",
            Price = 14.50m,
            ImageUrl = "not-a-valid-url",
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/plants", newPlant);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetAllPlants_Returns200AndIncludesCreatedPlant()
    {
        // Arrange
        var created = await CreateTestPlantAsync("Sansevieria");

        // Act
        var response = await _client.GetAsync("/api/plants");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var plants = await response.Content.ReadFromJsonAsync<List<PlantResponseDto>>();
        Assert.NotNull(plants);
        Assert.Contains(plants, p => p.Id == created.Id);
    }

    [Fact]
    public async Task GetPlantById_WhenDoesNotExist_Returns404NotFound()
    {
        // Act
        var response = await _client.GetAsync($"/api/plants/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PutPlant_WhenExists_Returns200AndUpdatesInPostgres()
    {
        // Arrange
        var created = await CreateTestPlantAsync("Ficus Lyrata");
        var updateDto = new UpdatePlantDto
        {
            Price = 39.99m,
            Stock = 12,
            ImageUrl = string.Empty,
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/plants/{created.Id}", updateDto);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<PlantResponseDto>();
        Assert.NotNull(updated);
        Assert.Equal(created.Id, updated.Id);
        Assert.Equal(updateDto.Price, updated.Price);
        Assert.Equal(updateDto.Stock, updated.Stock);
    }

    [Fact]
    public async Task DeletePlant_WhenExists_Returns204AndRemovesFromPostgres()
    {
        // Arrange
        var created = await CreateTestPlantAsync("Aloe Vera");

        // Act
        var deleteResponse = await _client.DeleteAsync($"/api/plants/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        var getResponse = await _client.GetAsync($"/api/plants/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task DeletePlant_WhenDoesNotExist_Returns404NotFound()
    {
        // Act
        var response = await _client.DeleteAsync($"/api/plants/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<PlantResponseDto> CreateTestPlantAsync(string name)
    {
        var dto = new CreatePlantDto
        {
            Name = name,
            ScientificName = $"{name} scientific",
            Description = $"Descripción de {name}",
            Price = 18.00m,
        };

        var response = await _client.PostAsJsonAsync("/api/plants", dto);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<PlantResponseDto>())!;
    }
}
