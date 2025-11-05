namespace UpsaMe.UpsaMe.Application.Features.Auth.Commands;

/// <summary>
/// Solicita un nuevo par de tokens (access/refresh) usando el refresh token actual.
/// </summary>
/// <param name="RefreshToken">Refresh token emitido previamente por el backend.</param>
/// <param name="ClientIp">IP del cliente (opcional, para auditoría/seguridad).</param>
/// <param name="UserAgent">User-Agent del cliente (opcional, para auditoría/seguridad).</param>
public sealed record RefreshTokenCommand(
    string RefreshToken,
    string? ClientIp = null,
    string? UserAgent = null
);