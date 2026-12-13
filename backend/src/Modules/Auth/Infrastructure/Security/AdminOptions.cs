namespace Plantarium.Modules.Auth.Infrastructure.Security;

public class AdminOptions
{
    public const string Section = "Admin";

    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}