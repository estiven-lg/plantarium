using System.Net.Http.Headers;
using System.Net.Http.Json;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Plantarium.Modules.Auth.Application.DTOs;
using Plantarium.Modules.Auth.Infrastructure.Persistence;
using Plantarium.Modules.Fruits.Infrastructure.Persistence;
using Plantarium.Modules.Plants.Infrastructure.Persistence;
using Plantarium.Modules.Seeds.Infrastructure.Persistence;

using Testcontainers.PostgreSql;

using Xunit;

namespace IntegrationTests;

public class PlantariumWebAppFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string TestJwtKey = "super-secret-test-key-for-plantarium-integration-tests-1234";
    private const string TestAdminUsername = "admin_test";
    private const string TestAdminEmail = "admin@plantarium.test";
    private const string TestAdminPassword = "Admin123!Test";

    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder("postgres:17-alpine")
        .WithDatabase("plantarium_test")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    private string? _adminToken;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration(config =>
        {
            config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = TestJwtKey,
                    ["Jwt:Issuer"] = "plantarium-test",
                    ["Jwt:Audience"] = "plantarium-test-clients",
                    ["Admin:Username"] = TestAdminUsername,
                    ["Admin:Email"] = TestAdminEmail,
                    ["Admin:Password"] = TestAdminPassword,
                }
            );
        });

        builder.ConfigureTestServices(services =>
        {
            var connectionString = _dbContainer.GetConnectionString();

            // Reemplazamos los 4 DbContext para que apunten al contenedor de prueba
            ReplaceDbContext<FruitDbContext>(services, connectionString);
            ReplaceDbContext<SeedDbContext>(services, connectionString);
            ReplaceDbContext<PlantDbContext>(services, connectionString);
            ReplaceDbContext<AuthDbContext>(services, connectionString);
        });
    }

    public async Task<HttpClient> CreateAdminClientAsync()
    {
        var client = CreateClient();

        if (_adminToken is null)
        {
            var loginResponse = await client.PostAsJsonAsync(
                "/api/auth/sign-in",
                new LoginRequest(TestAdminEmail, TestAdminPassword)
            );
            loginResponse.EnsureSuccessStatusCode();
            var auth = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
            _adminToken = auth?.Result?.AccessToken
                ?? throw new InvalidOperationException("No se pudo obtener el token de admin para pruebas.");
        }

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _adminToken);
        return client;
    }

    private static void ReplaceDbContext<TContext>(
        IServiceCollection services,
        string connectionString
    )
        where TContext : DbContext
    {
        services.RemoveAll<DbContextOptions<TContext>>();
        services.AddDbContext<TContext>(options => options.UseNpgsql(connectionString));
    }

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();

        // Aplicamos las migraciones de los 3 módulos en el PostgreSQL temporal
        using var scope = Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<FruitDbContext>().Database.MigrateAsync();
        await scope.ServiceProvider.GetRequiredService<SeedDbContext>().Database.MigrateAsync();
        await scope.ServiceProvider.GetRequiredService<PlantDbContext>().Database.MigrateAsync();
        await scope.ServiceProvider.GetRequiredService<AuthDbContext>().Database.MigrateAsync();
    }

    public new async Task DisposeAsync()
    {
        await _dbContainer.StopAsync();
        await base.DisposeAsync();
    }
}