using UpsaMe.UpsaMe.Api.Auth.Jwt;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Auth.Commands;
using UpsaMe.UpsaMe.Application.Features.Auth.Handlers;
using IJwtTokenService = UpsaMe.UpsaMe.Application.Abstractions.IJwtTokenService;

namespace UpsaMe.UpsaMe.Application.Features.Auth.Handlers;

/// <summary>
/// Maneja la renovación de tokens usando un refresh token válido.
/// (En esta versión simplificada, no se guarda en base de datos.)
/// </summary>
public sealed class RefreshTokenHandler
{
    private readonly IJwtTokenService _jwt;
    private readonly IDateTimeProvider _time;

    public RefreshTokenHandler(IJwtTokenService jwt, IDateTimeProvider time)
    {
        _jwt = jwt;
        _time = time;
    }

    public Task<Result<AuthResult>> HandleAsync(RefreshTokenCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.RefreshToken))
            return Task.FromResult(Result<AuthResult>.Fail("Refresh token inválido.", "INVALID_TOKEN"));

        // ⚠️ En producción deberías validar el refresh token contra base de datos
        // o lista blanca, para evitar reutilización.
        var userId = _jwt.GetUserIdFromRefreshToken(command.RefreshToken);
        if (userId is null)
            return Task.FromResult(Result<AuthResult>.Fail("Token expirado o no válido.", "EXPIRED_TOKEN"));

        var accessToken = _jwt.GenerateAccessToken(userId, "Usuario", "User");
        var newRefreshToken = _jwt.GenerateRefreshToken();

        var result = new AuthResult
        {
            UserId = Guid.Parse(userId),
            FullName = "Usuario",
            Email = "",
            AccessToken = accessToken,
            RefreshToken = newRefreshToken,
            ExpiresAt = _time.UtcNow.AddMinutes(240)
        };

        return Task.FromResult(Result<AuthResult>.Ok(result));
    }
}