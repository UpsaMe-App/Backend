using Google.Apis.Auth;

// <-- IMPORTANTE

namespace UpsaMe.UpsaMe.Api.Auth.GoogleOAuth;

public sealed class GoogleTokenPayload
{
    public string Email { get; init; } = default!;
    public string? FullName { get; init; }
    public string? HostedDomain { get; init; }
    public bool EmailVerified { get; init; }
}

public interface IGoogleTokenValidator
{
    Task<GoogleTokenPayload> ValidateAsync(string idToken, CancellationToken ct = default);
    bool IsInstitutional(GoogleTokenPayload payload, string requiredDomain);
}

public sealed class GoogleTokenValidator : IGoogleTokenValidator
{
    public async Task<GoogleTokenPayload> ValidateAsync(string idToken, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(idToken))
            throw new ArgumentException("id_token requerido.", nameof(idToken));

        var settings = new GoogleJsonWebSignature.ValidationSettings
        {
            // Si más adelante usas ClientId fijo:
            // Audience = new[] { "TU_CLIENT_ID.apps.googleusercontent.com" }
        };

        var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);

        return new GoogleTokenPayload
        {
            Email = payload.Email,
            FullName = payload.Name,
            HostedDomain = payload.HostedDomain,
            EmailVerified = payload.EmailVerified
        };
    }

    public bool IsInstitutional(GoogleTokenPayload payload, string requiredDomain)
    {
        if (!payload.EmailVerified) return false;

        if (!payload.Email.EndsWith("@" + requiredDomain, StringComparison.OrdinalIgnoreCase))
            return false;

        if (!string.IsNullOrEmpty(payload.HostedDomain) &&
            !payload.HostedDomain.Equals(requiredDomain, StringComparison.OrdinalIgnoreCase))
            return false;

        return true;
    }
}