namespace SmartMenu.Shared.Auth;

public class JwtSettings
{
    public string Secret { get; set; } = "SuperSecretKeyForSmartMenuJWT2025!@#$%^&*()_+1234567890";
    public string Issuer { get; set; } = "SmartMenu";
    public string Audience { get; set; } = "SmartMenuClients";
    public int ExpiryMinutes { get; set; } = 480;
}
