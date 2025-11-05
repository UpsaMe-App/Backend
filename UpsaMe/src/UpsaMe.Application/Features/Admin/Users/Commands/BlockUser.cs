namespace UpsaMe.UpsaMe.Application.Features.Admin.Users.Commands;

/// <summary>
/// Bloquea a un usuario. Puede ser permanente o temporal (hasta BlockUntilUtc).
/// </summary>
public sealed record BlockUserCommand(
    Guid AdminId,                 // quién ejecuta la acción (admin/mod)
    Guid TargetUserId,            // a quién se bloquea
    string Reason,                // motivo
    DateTime? BlockUntilUtc = null, // si viene null => bloqueo permanente
    string? Notes = null          // notas internas opcionales
);