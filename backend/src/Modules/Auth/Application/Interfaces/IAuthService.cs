using Plantarium.Modules.Auth.Application.DTOs;

namespace Plantarium.Modules.Auth.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse?> LoginAsync(LoginRequest request);
    void Logout(string jti, DateTimeOffset expiresAt);
}