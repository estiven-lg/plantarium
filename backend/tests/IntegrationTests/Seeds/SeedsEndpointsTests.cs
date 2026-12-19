using System.Net;
using System.Net.Http.Json;

using Plantarium.Modules.Seeds.Application.DTOs;

namespace IntegrationTests.Seeds;

public class SeedsEndpointsTests : IClassFixture<PlantariumWebAppFactory>
{
    private readonly PlantariumWebAppFactory _factory;
    private readonly HttpClient _client;

    public SeedsEndpointsTests(PlantariumWebAppFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostSeed_WithValidData_Returns201AndPersistsInPostgres()
    {
        // Arrange
        var newSeed = new CreateSeedDto
        {
            Name = "Semilla de Tomate",
            Description = "Semillas orgánicas de tomate cherry.",
        };

        // Act
        var adminClient = await _factory.CreateAdminClientAsync();
        var response = await adminClient.PostAsJsonAsync("/api/seeds", newSeed);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<SeedResponseDto>();
        Assert.NotNull(created);
        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal(newSeed.Name, created.Name);
        Assert.Equal(newSeed.Description, created.Description);

        var getResponse = await _client.GetAsync($"/api/seeds/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task PostSeed_WithInvalidImageUrl_Returns400BadRequest()
    {
        // Arrange
        var newSeed = new CreateSeedDto
        {
            Name = "Semilla de Albahaca",
            Description = "Semillas aromáticas.",
            ImageUrl = "not-a-valid-url",
        };

        // Act
        var adminClient = await _factory.CreateAdminClientAsync();
        var response = await adminClient.PostAsJsonAsync("/api/seeds", newSeed);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetAllSeeds_Returns200AndIncludesCreatedSeed()
    {
        // Arrange
        var created = await CreateTestSeedAsync("Semilla de Girasol");

        // Act
        var response = await _client.GetAsync("/api/seeds/all");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var seeds = await response.Content.ReadFromJsonAsync<List<SeedResponseDto>>();
        Assert.NotNull(seeds);
        Assert.Contains(seeds, s => s.Id == created.Id);
    }

    [Fact]
    public async Task GetSeedById_WhenDoesNotExist_Returns404NotFound()
    {
        // Act
        var response = await _client.GetAsync($"/api/seeds/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PutSeed_WhenExists_Returns204AndUpdatesInPostgres()
    {
        // Arrange
        var created = await CreateTestSeedAsync("Semilla de Cilantro");
        var updateDto = new UpdateSeedDto
        {
            Name = "Semilla de Cilantro Premium",
            Description = "Descripción actualizada.",
            ImageUrl = string.Empty,
        };

        // Act
        var adminClient = await _factory.CreateAdminClientAsync();
        var response = await adminClient.PutAsJsonAsync($"/api/seeds/{created.Id}", updateDto);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var updated = await _client.GetFromJsonAsync<SeedResponseDto>($"/api/seeds/{created.Id}");
        Assert.NotNull(updated);
        Assert.Equal(updateDto.Name, updated.Name);
        Assert.Equal(updateDto.Description, updated.Description);
    }

    [Fact]
    public async Task PutSeed_WhenDoesNotExist_Returns404NotFound()
    {
        // Arrange
        var updateDto = new UpdateSeedDto
        {
            Name = "Inexistente",
            Description = "No existe",
        };

        // Act
        var adminClient = await _factory.CreateAdminClientAsync();
        var response = await adminClient.PutAsJsonAsync($"/api/seeds/{Guid.NewGuid()}", updateDto);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteSeed_WhenExists_Returns204AndRemovesFromPostgres()
    {
        // Arrange
        var created = await CreateTestSeedAsync("Semilla de Lechuga");

        // Act
        var adminClient = await _factory.CreateAdminClientAsync();
        var deleteResponse = await adminClient.DeleteAsync($"/api/seeds/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        var getResponse = await _client.GetAsync($"/api/seeds/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task DeleteSeed_WhenDoesNotExist_Returns404NotFound()
    {
        // Act
        var adminClient = await _factory.CreateAdminClientAsync();
        var response = await adminClient.DeleteAsync($"/api/seeds/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task MutatingEndpoints_WithoutAuth_Return401Unauthorized()
    {
        var postResponse = await _client.PostAsJsonAsync("/api/seeds", new CreateSeedDto
        {
            Name = "Sin Auth",
            Description = "Test",
        });
        var putResponse = await _client.PutAsJsonAsync($"/api/seeds/{Guid.NewGuid()}", new UpdateSeedDto
        {
            Name = "Sin Auth",
            Description = "Test",
        });
        var deleteResponse = await _client.DeleteAsync($"/api/seeds/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Unauthorized, postResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, putResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, deleteResponse.StatusCode);
    }

    private async Task<SeedResponseDto> CreateTestSeedAsync(string name)
    {
        var dto = new CreateSeedDto
        {
            Name = name,
            Description = $"Descripción de {name}",
        };

        var adminClient = await _factory.CreateAdminClientAsync();
        var response = await adminClient.PostAsJsonAsync("/api/seeds", dto);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<SeedResponseDto>())!;
    }
}