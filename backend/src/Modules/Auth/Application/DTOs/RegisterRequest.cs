using System.ComponentModel.DataAnnotations;

namespace Plantarium.Modules.Auth.Application.DTOs;

public record RegisterRequest(
    [Required, StringLength(50, MinimumLength = 3)] string Username,
    [Required, EmailAddress] string Email,
    [Required] string Password);
