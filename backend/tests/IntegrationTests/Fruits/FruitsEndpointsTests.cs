using System.Net;
using System.Net.Http.Json;

using Xunit;

namespace IntegrationTests.Fruits;

public class FruitsEndpointsTests : IClassFixture<PlantariumWebAppFactory>
{
    private readonly PlantariumWebAppFactory _factory;
    private readonly HttpClient _client;

    public FruitsEndpointsTests(PlantariumWebAppFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostFruit_withValidData_Returns201AndPersistsInPostgres()
    {
        // Arrange (usa null en ImageUrl si el validador HTTP hace llamadas reales a internet)
        var newFruit = new CreateFruitDto
        {
            Name = "Guayaba",
            ScientificName = "guayabus",
            Description = "Fruta tropical deliciosa",
            Price = 2.99m,
            Stock = 50,
        };

        // Act
        var adminClient = await _factory.CreateAdminClientAsync();
        var response = await adminClient.PostAsJsonAsync("/api/fruits", newFruit);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<FruitResponseDto>();
        Assert.NotNull(created);
        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal(newFruit.Name, created.Name);
        Assert.Equal(newFruit.ScientificName, created.ScientificName);
        Assert.Equal(newFruit.Price, created.Price);
        Assert.Equal(newFruit.Stock, created.Stock);

        var getResponse = await _client.GetAsync($"/api/fruits/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task PostFruit_WithInvalidImageUrl_Returns400BadRequest()
    {
        // Arrange
        var newFruit = new CreateFruitDto
        {
            Name = "Mango",
            ScientificName = "Mangifera indica",
            Description = "Fruta tropical dulce",
            Price = 3.50m,
            Stock = 20,
            ImageUrl = "not-a-valid-url",
        };

        // Act
        var adminClient = await _factory.CreateAdminClientAsync();
        var response = await adminClient.PostAsJsonAsync("/api/fruits", newFruit);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetAllFruits_Returns200AndIncludesCreatedFruit()
    {
        // Arrange
        var created = await CreateTestFruitAsync("Papaya");

        // Act
        var response = await _client.GetAsync("/api/fruits/all");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var fruits = await response.Content.ReadFromJsonAsync<List<FruitResponseDto>>();
        Assert.NotNull(fruits);
        Assert.Contains(fruits, f => f.Id == created.Id);
    }

    [Fact]
    public async Task GetFruitById_WhenDoesNotExist_Returns404NotFound()
    {
        // Act
        var response = await _client.GetAsync($"/api/fruits/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PutFruit_WhenExists_Returns200AndUpdatesInPostgres()
    {
        // Arrange
        var created = await CreateTestFruitAsync("Pera");
        var updateDto = new UpdateFruitDto
        {
            Price = 4.25m,
            Stock = 75,
            ImageUrl = string.Empty,
        };

        // Act
        var adminClient = await _factory.CreateAdminClientAsync();
        var response = await adminClient.PutAsJsonAsync($"/api/fruits/{created.Id}", updateDto);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<FruitResponseDto>();
        Assert.NotNull(updated);
        Assert.Equal(created.Id, updated.Id);
        Assert.Equal(updateDto.Price, updated.Price);
        Assert.Equal(updateDto.Stock, updated.Stock);
    }

    [Fact]
    public async Task PutFruit_WhenDoesNotExist_Returns404NotFound()
    {
        // Arrange
        var updateDto = new UpdateFruitDto
        {
            Price = 4.25m,
            Stock = 75,
        };

        // Act
        var adminClient = await _factory.CreateAdminClientAsync();
        var response = await adminClient.PutAsJsonAsync($"/api/fruits/{Guid.NewGuid()}", updateDto);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteFruit_WhenExists_Returns204AndRemovesFromPostgres()
    {
        // Arrange
        var created = await CreateTestFruitAsync("Melón");

        // Act
        var adminClient = await _factory.CreateAdminClientAsync();
        var deleteResponse = await adminClient.DeleteAsync($"/api/fruits/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        var getResponse = await _client.GetAsync($"/api/fruits/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task DeleteFruit_WhenDoesNotExist_Returns404NotFound()
    {
        // Act
        var adminClient = await _factory.CreateAdminClientAsync();
        var response = await adminClient.DeleteAsync($"/api/fruits/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task MutatingEndpoints_WithoutAuth_Return401Unauthorized()
    {
        var postResponse = await _client.PostAsJsonAsync("/api/fruits", new CreateFruitDto
        {
            Name = "Sin Auth",
            ScientificName = "No auth",
            Description = "Test",
            Price = 1.00m,
            Stock = 1,
        });
        var putResponse = await _client.PutAsJsonAsync($"/api/fruits/{Guid.NewGuid()}", new UpdateFruitDto
        {
            Price = 1.00m,
            Stock = 1,
        });
        var deleteResponse = await _client.DeleteAsync($"/api/fruits/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Unauthorized, postResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, putResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, deleteResponse.StatusCode);
    }

    private async Task<FruitResponseDto> CreateTestFruitAsync(string name)
    {
        var dto = new CreateFruitDto
        {
            Name = name,
            ScientificName = $"{name} scientific",
            Description = $"Descripción de {name}",
            Price = 2.50m,
            Stock = 10,
        };

        var adminClient = await _factory.CreateAdminClientAsync();
        var response = await adminClient.PostAsJsonAsync("/api/fruits", dto);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<FruitResponseDto>())!;
    }
}