namespace DgeNews.Business.Auth;

public sealed class JwtOptions
{
    public const string Section = "Jwt";

    public string Issuer { get; set; } = "DgeNews";
    public string Audience { get; set; } = "DgeNews.Client";
    public string SigningKey { get; set; } = "";
    public int ExpiryMinutes { get; set; } = 15;
}
