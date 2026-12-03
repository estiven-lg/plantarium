using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Plantarium.Modules.Fruits.Infrastructure.Persistence;
using Plantarium.Modules.Plants.Infrastructure.Persistence;
using Plantarium.Modules.Seeds.Infrastructure.Persistence;

using Testcontainers.PostgreSql;

using Xunit;

namespace IntegrationTests;

public class PlantariumWebAppFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder("postgres:17-alpine")
        .WithDatabase("plantarium_test")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            var connectionString = _dbContainer.GetConnectionString();

            // Reemplazamos los 3 DbContext para que apunten al contenedor de prueba
            ReplaceDbContext<FruitDbContext>(services, connectionString);
            ReplaceDbContext<SeedDbContext>(services, connectionString);
            ReplaceDbContext<PlantDbContext>(services, connectionString);
        });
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
    }

    public new async Task DisposeAsync()
    {
        await _dbContainer.StopAsync();
        await base.DisposeAsync();
    }
}