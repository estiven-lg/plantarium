using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Plantarium.Modules.Auth.Application.Interfaces;
using Plantarium.Modules.Auth.Application.Services;
using Plantarium.Modules.Auth.Domain.Entities;
using Plantarium.Modules.Auth.Infrastructure.Persistence;
using Plantarium.Modules.Auth.Infrastructure.Security;

namespace Plantarium.Modules.Auth.Extensions;

public static class AuthModuleExtensions
{
    public static IServiceCollection AddAuthModule(this IServiceCollection services)
    {
        return services.AddIdentity().AddJwt().AddAdminSeed().AddAuthServices();
    }

    private static IServiceCollection AddIdentity(this IServiceCollection services)
    {
        services
            .AddIdentityCore<ApplicationUser>(o =>
            {
                o.User.RequireUniqueEmail = true;
                o.Password.RequiredLength = 10;
                o.Password.RequireNonAlphanumeric = false;
                o.Lockout.MaxFailedAccessAttempts = 5;
                o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AuthDbContext>();

        return services;
    }

    private static IServiceCollection AddJwt(this IServiceCollection services)
    {
        services
            .AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.Section)
            .Validate(o => o.Key.Length >= 32, "Jwt:Key debe tener al menos 32 caracteres")
            .ValidateOnStart();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        // Se configura aparte para poder leer JwtOptions ya resuelto (sin parámetro config)
        services
            .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>(
                (bearer, jwtOptions) =>
                {
                    var jwt = jwtOptions.Value;

                    bearer.MapInboundClaims = false; // conserva "sub", "role" y "jti" tal cual
                    bearer.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwt.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwt.Audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwt.Key)
                        ),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromSeconds(30),
                        NameClaimType = "name",
                        RoleClaimType = "role",
                    };

                    bearer.Events = new JwtBearerEvents
                    {
                        OnTokenValidated = ctx =>
                        {
                            var jti = ctx.Principal?.FindFirstValue("jti");
                            var blacklist =
                                ctx.HttpContext.RequestServices.GetRequiredService<ITokenBlacklist>();

                            if (jti is null || blacklist.IsRevoked(jti))
                                ctx.Fail("Token revocado");

                            return Task.CompletedTask;
                        },
                    };
                }
            );

        services.AddAuthorization();

        return services;
    }

    private static IServiceCollection AddAdminSeed(this IServiceCollection services)
    {
        services
            .AddOptions<AdminOptions>()
            .BindConfiguration(AdminOptions.Section)
            .Validate(
                o =>
                    !string.IsNullOrWhiteSpace(o.Username)
                    && !string.IsNullOrWhiteSpace(o.Email)
                    && !string.IsNullOrWhiteSpace(o.Password),
                "Admin:Username, Admin:Email y Admin:Password son obligatorios"
            )
            .ValidateOnStart();

        services.AddHostedService<AdminSeeder>();

        return services;
    }

    private static IServiceCollection AddAuthServices(this IServiceCollection services)
    {
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddSingleton<ITokenBlacklist, InMemoryTokenBlacklist>();
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
