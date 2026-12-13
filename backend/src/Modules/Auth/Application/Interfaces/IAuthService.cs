using Plantarium.Modules.Auth.Application.DTOs;

namespace Plantarium.Modules.Auth.Application.Interfaces;

public interface IAuthService
{
    Task<(AuthResponse? Result, IEnumerable<string> Errors)> RegisterAsync(RegisterRequest request);
    Task<AuthResponse?> LoginAsync(LoginRequest request);
    void Logout(string jti, DateTimeOffset expiresAt);
}