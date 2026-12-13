using System.ComponentModel.DataAnnotations;

namespace Plantarium.Modules.Auth.Application.DTOs;

public record LoginRequest(
    [Required] string Email,
    [Required] string Password);
