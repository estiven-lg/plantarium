namespace Plantarium.Modules.Auth.Infrastructure.Security;

public class JwtOptions
{
    public const string Section = "Jwt";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "plantarium";
    public string Audience { get; set; } = "plantarium-clients";
    public int ExpiresMinutes { get; set; } = 30;
}