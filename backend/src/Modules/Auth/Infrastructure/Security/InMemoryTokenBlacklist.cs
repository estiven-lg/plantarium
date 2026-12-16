using System.Collections.Concurrent;
using Plantarium.Modules.Auth.Application.Interfaces;

namespace Plantarium.Modules.Auth.Infrastructure.Security;

public class InMemoryTokenBlacklist : ITokenBlacklist
{
    private readonly ConcurrentDictionary<string, DateTimeOffset> _revoked = new();

    public void Revoke(string jti, DateTimeOffset expiresAt)
    {
        _revoked[jti] = expiresAt;

        // un token ya expirado no necesita seguir en la lista
        foreach (var (key, exp) in _revoked)
            if (exp < DateTimeOffset.UtcNow)
                _revoked.TryRemove(key, out _);
    }

    public bool IsRevoked(string jti) => _revoked.ContainsKey(jti);
}