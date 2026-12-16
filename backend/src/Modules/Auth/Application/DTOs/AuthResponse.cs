using System.ComponentModel.DataAnnotations;

namespace Plantarium.Modules.Auth.Application.DTOs;

public record AuthResult(string AccessToken, DateTime ExpiresAt, UserDto User);

public record AuthResponse(AuthResult? Result, IEnumerable<string> Errors);
