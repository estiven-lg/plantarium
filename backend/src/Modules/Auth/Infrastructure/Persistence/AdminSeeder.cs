using System.Reflection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Plantarium.Modules.Auth.Domain.Entities;
using Plantarium.Modules.Auth.Infrastructure.Security;

namespace Plantarium.Modules.Auth.Infrastructure.Persistence;

public class AdminSeeder(
    IServiceProvider services,
    IOptions<AdminOptions> options,
    ILogger<AdminSeeder> logger
) : IHostedService
{
    public static readonly string[] Roles = ["Admin", "User"];

    public async Task StartAsync(CancellationToken ct)
    {
        if (Environment.GetEnvironmentVariable("SKIP_SEEDER") == "true")
        {
            return;
        }
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
        await dbContext.Database.MigrateAsync(ct);

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var admin = options.Value;

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var user = await userManager.FindByEmailAsync(admin.Email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = admin.Username,
                Email = admin.Email,
                EmailConfirmed = true,
                DisplayName = admin.Username,
            };

            var result = await userManager.CreateAsync(user, admin.Password);
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    "No se pudo crear el admin: "
                        + string.Join(", ", result.Errors.Select(e => e.Description))
                );

            logger.LogInformation("Admin inicial creado: {Email}", admin.Email);
        }

        if (!await userManager.IsInRoleAsync(user, "Admin"))
            await userManager.AddToRoleAsync(user, "Admin");
    }

    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
}
