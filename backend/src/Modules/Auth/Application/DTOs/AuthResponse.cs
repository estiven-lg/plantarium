using System.ComponentModel.DataAnnotations;

namespace Plantarium.Modules.Auth.Application.DTOs;

public record AuthResponse(string AccessToken, DateTime ExpiresAt, UserDto User);