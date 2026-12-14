using Microsoft.AspNetCore.Identity;
using Plantarium.Modules.Auth.Application.DTOs;
using Plantarium.Modules.Auth.Application.Interfaces;
using Plantarium.Modules.Auth.Domain.Entities;

namespace Plantarium.Modules.Auth.Application.Services;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    ITokenService tokenService,
    ITokenBlacklist blacklist
) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.Username,
            Email = request.Email,
            DisplayName = request.Username,
        };

        var created = await userManager.CreateAsync(user, request.Password);
        if (!created.Succeeded)
            return new AuthResponse(null, created.Errors.Select(e => e.Description));

        await userManager.AddToRoleAsync(user, "User"); // siempre "User"

        var roles = await userManager.GetRolesAsync(user);
        var token = tokenService.CreateToken(user, roles);

        var authResult = new AuthResult(
            token.AccessToken,
            token.ExpiresAt,
            new UserDto(user.Id, user.UserName!, user.Email!, roles)
        );

        return new AuthResponse(authResult, []);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return null;

        if (await userManager.IsLockedOutAsync(user))
            return null;

        if (!await userManager.CheckPasswordAsync(user, request.Password))
        {
            await userManager.AccessFailedAsync(user); // cuenta intentos para el lockout
            return null;
        }

        await userManager.ResetAccessFailedCountAsync(user);

        var roles = await userManager.GetRolesAsync(user);
        var token = tokenService.CreateToken(user, roles);

        var authResult = new AuthResult(
            token.AccessToken,
            token.ExpiresAt,
            new UserDto(user.Id, user.UserName!, user.Email!, roles)
        );
        return new AuthResponse(authResult, []);
    }

    public void Logout(string jti, DateTimeOffset expiresAt) => blacklist.Revoke(jti, expiresAt);
}
