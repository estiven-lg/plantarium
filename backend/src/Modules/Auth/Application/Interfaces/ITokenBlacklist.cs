namespace Plantarium.Modules.Auth.Application.Interfaces;

public interface ITokenBlacklist
{
    void Revoke(string jti, DateTimeOffset expiresAt);
    bool IsRevoked(string jti);
}