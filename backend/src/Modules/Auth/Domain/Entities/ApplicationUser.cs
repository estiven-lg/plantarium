using Microsoft.AspNetCore.Identity;

namespace Plantarium.Modules.Auth.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
}