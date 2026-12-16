using System.ComponentModel.DataAnnotations;

namespace Plantarium.Modules.Auth.Application.DTOs;

public record UserDto(string Id, string Username, string Email, IEnumerable<string> Roles);

