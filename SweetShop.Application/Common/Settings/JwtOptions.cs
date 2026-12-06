namespace SweetShop.Application.Common.Settings;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string SecretKey { get; set; } = null!;

    public string Issuer { get; set; } = null!;

    public string Audience { get; set; } = null!;

    public int AccessTokenMinutes { get; set; }

    public int RefreshTokenDays { get; set; }
}
