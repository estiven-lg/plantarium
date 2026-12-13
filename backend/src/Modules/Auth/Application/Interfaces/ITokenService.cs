using Plantarium.Modules.Auth.Domain.Entities;

namespace Plantarium.Modules.Auth.Application.Interfaces;

public record TokenResult(string AccessToken, DateTime ExpiresAt);

public interface ITokenService
{
    TokenResult CreateToken(ApplicationUser user, IEnumerable<string> roles);
}