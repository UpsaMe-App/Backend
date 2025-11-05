namespace UpsaMe.UpsaMe.Api.Auth.Jwt;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "UpsaMe";
    public string Audience { get; init; } = "UpsaMe.Clients";
    public string Key { get; init; } = default!; // clave secreta (mín. 32 chars para HS256)
    public int ExpiryMinutes { get; init; } = 120;
}