namespace UpsaMe.UpsaMe.Application.Abstractions;
//De aqui necesitamos crear un CurrentUserService en Services de UpsaMe.Application

/// <summary>
/// Información del usuario actual (extraída del contexto de ejecución, p.ej. HttpContext).
/// No depende de ASP.NET para que sea testeable en Application.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>Indica si hay usuario autenticado en el contexto.</summary>
    bool IsAuthenticated { get; }

    /// <summary>Id del usuario (Guid) si está autenticado; null en caso contrario.</summary>
    Guid? UserId { get; }

    /// <summary>Correo institucional (si el claim/email está presente); null si no disponible.</summary>
    string? Email { get; }

    /// <summary>Nombre completo (si está presente en los claims); null si no disponible.</summary>
    string? FullName { get; }

    /// <summary>Roles del usuario actual (ej. Student, Moderator, SuperAdmin).</summary>
    IReadOnlyCollection<string> Roles { get; }

    /// <summary>
    /// True si el usuario posee el rol indicado.
    /// </summary>
    bool IsInRole(string role);

    /// <summary>
    /// Devuelve el Id del usuario o lanza InvalidOperationException si no hay autenticación.
    /// Útil en comandos donde el usuario debe estar logueado sí o sí.
    /// </summary>
    Guid GetUserIdOrThrow();
}