using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Api.Auth.GoogleOAuth;
using UpsaMe.UpsaMe.Api.Auth.Jwt;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Auth.Commands;
using UpsaMe.UpsaMe.Infrastructure.Persistence;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Domain.ValueObjects;
using IJwtTokenService = UpsaMe.UpsaMe.Application.Abstractions.IJwtTokenService; // 👈 Para Email

namespace UpsaMe.UpsaMe.Application.Features.Auth.Handlers;

/// <summary>
/// Maneja el inicio de sesión con Google OAuth.
/// Valida el dominio institucional, crea el usuario si no existe y devuelve tokens.
/// </summary>
public sealed class GoogleLoginHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly IGoogleTokenValidator _googleValidator;   // 👈 quitado el espacio raro
    private readonly IJwtTokenService _jwt;
    private readonly IDateTimeProvider _time;

    private const string RequiredDomain = "estudiantes.upsa.edu.bo";

    public GoogleLoginHandler(
        UpsaMeDbContext db,
        IGoogleTokenValidator googleValidator,
        IJwtTokenService jwt,
        IDateTimeProvider time)
    {
        _db = db;
        _googleValidator = googleValidator;
        _jwt = jwt;
        _time = time;
    }

    public async Task<Result<AuthResult>> HandleAsync(
        GoogleLoginCommand command,
        CancellationToken ct = default)
    {
        // 1️⃣ Validar el token de Google
        var payload = await _googleValidator.ValidateAsync(command.IdToken, ct);

        if (payload is null)
        {
            return Result<AuthResult>.Fail(
                "Token de Google inválido o expirado.",
                "INVALID_GOOGLE_TOKEN");
        }

        // 2️⃣ Validar dominio institucional
        if (!_googleValidator.IsInstitutional(payload, RequiredDomain))
        {
            return Result<AuthResult>.Fail(
                "Solo se permiten correos institucionales UPSA.",
                "FORBIDDEN_DOMAIN");
        }

        // 3️⃣ Buscar usuario o crearlo
        var existingUser = await _db.Users
            .FirstOrDefaultAsync(u => u.InstitutionalEmail.Value == payload.Email, ct);

        if (existingUser is null)
        {
            existingUser = new User
            {
                Id = Guid.NewGuid(),
                FullName = string.IsNullOrWhiteSpace(payload.FullName)
                    ? payload.Email.Split('@')[0]
                    : payload.FullName,
                InstitutionalEmail = new Email(payload.Email),
                CreatedAt = _time.UtcNow
            };

            _db.Users.Add(existingUser);
            await _db.SaveChangesAsync(ct);
        }

        // 4️⃣ Emitir tokens JWT
        var accessToken = _jwt.GenerateAccessToken(
            userId: existingUser.Id.ToString(),
            fullName: existingUser.FullName,
            roles: "User");

        var refreshToken = _jwt.GenerateRefreshToken();

        return Result<AuthResult>.Ok(new AuthResult
        {
            UserId = existingUser.Id,
            FullName = existingUser.FullName,
            Email = existingUser.InstitutionalEmail.Value,
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = _time.UtcNow.AddMinutes(240) // 4 horas de sesión, por ejemplo
        });
    }
}

/// <summary>
/// Objeto de retorno con los datos del login exitoso.
/// </summary>
public sealed class AuthResult
{
    public Guid UserId { get; init; }
    public string FullName { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string AccessToken { get; init; } = default!;
    public string RefreshToken { get; init; } = default!;
    public DateTime ExpiresAt { get; init; }
}
