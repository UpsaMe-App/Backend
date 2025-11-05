using System.Security.Claims;
using UpsaMe.UpsaMe.Api.Auth.Jwt;
using UpsaMe.UpsaMe.Api.Auth.Policies;

namespace UpsaMe.UpsaMe.Api.Auth.GoogleOAuth;

public sealed class GoogleAuthResult
{
    public bool Success { get; init; }
    public string? Error { get; init; }
    public string? JwtToken { get; init; }

    public string? Email { get; init; }
    public string? FullName { get; init; }
}

public interface IGoogleAuthHandler
{
    Task<GoogleAuthResult> AuthenticateAsync(string idToken, CancellationToken ct = default);
}

public sealed class GoogleAuthHandler : IGoogleAuthHandler
{
    private readonly IGoogleTokenValidator _validator;
    private readonly IJwtTokenService _jwt;

    private const string RequiredDomain = "estudiantes.upsa.edu.bo";

    public GoogleAuthHandler(IGoogleTokenValidator validator, IJwtTokenService jwt)
    {
        _validator = validator;
        _jwt = jwt;
    }

    public async Task<GoogleAuthResult> AuthenticateAsync(string idToken, CancellationToken ct = default)
    {
        var payload = await _validator.ValidateAsync(idToken, ct);

        if (!_validator.IsInstitutional(payload, RequiredDomain))
        {
            return new GoogleAuthResult
            {
                Success = false,
                Error = "Correo no pertenece al dominio institucional o no está verificado."
            };
        }

        // Aquí normalmente buscarías/crearías el usuario en DB y obtendrías su Id real.
        // Para no depender aún de la infraestructura, generamos un Guid temporal.
        // Luego, en tu UsersRepository, reemplazas por el Id real.
        var userId = Guid.NewGuid();

        var extra = new[]
        {
            new Claim("hd", payload.HostedDomain ?? RequiredDomain),
            new Claim("provider", "google")
        };

        var jwt = _jwt.CreateToken(
            userId: userId,
            email: payload.Email,
            fullName: payload.FullName ?? payload.Email,
            role: Roles.Student,
            extraClaims: extra
        );

        return new GoogleAuthResult
        {
            Success = true,
            JwtToken = jwt,
            Email = payload.Email,
            FullName = payload.FullName
        };
    }
}
