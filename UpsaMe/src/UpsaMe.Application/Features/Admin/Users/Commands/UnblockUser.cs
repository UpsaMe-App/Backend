namespace UpsaMe.UpsaMe.Application.Features.Admin.Users.Commands;

/// <summary>
/// Quita el bloqueo de un usuario.
/// </summary>
public sealed record UnblockUserCommand(
    Guid AdminId,       // quién ejecuta la acción (admin/mod)
    Guid TargetUserId,  // a quién se desbloquea
    string? Notes = null
);