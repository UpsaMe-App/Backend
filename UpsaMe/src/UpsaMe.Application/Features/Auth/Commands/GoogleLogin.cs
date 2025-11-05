namespace UpsaMe.UpsaMe.Application.Features.Auth.Commands;

/// <summary>
/// Inicia sesión con Google ID Token (OAuth) y crea/actualiza sesión en UpsaMe.
/// La validación del dominio institucional ocurre en el handler/servicio.
/// </summary>
/// <param name="IdToken">ID Token de Google (JWT) recibido del cliente.</param>
/// <param name="RequiredDomain">
/// Dominio requerido (p.ej. "estudiantes.upsa.edu.bo") para restringir acceso.
/// Si viene null o vacío, el handler decidirá la política por defecto.
/// </param>
/// <param name="ClientIp">IP del cliente (opcional, para auditoría/seguridad).</param>
/// <param name="UserAgent">User-Agent del cliente (opcional, para auditoría/seguridad).</param>
public sealed record GoogleLoginCommand(
    string IdToken,
    string? RequiredDomain = null,
    string? ClientIp = null,
    string? UserAgent = null
);