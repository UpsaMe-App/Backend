namespace UpsaMe.UpsaMe.Application.Features.Posts.Commands;

/// <summary>
/// Elimina un Post. Por defecto realiza soft-delete; si Hard=true, borrado definitivo.
/// </summary>
public sealed record DeletePostCommand(
    Guid PostId,
    bool Hard = false
);