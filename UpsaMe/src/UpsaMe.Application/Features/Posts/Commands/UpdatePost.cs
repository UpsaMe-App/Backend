namespace UpsaMe.UpsaMe.Application.Features.Posts.Commands;

/// <summary>
/// Actualiza campos editables de un Post. Solo el autor puede hacerlo.
/// Cualquier campo null se ignora (no se modifica).
/// </summary>
public sealed record UpdatePostCommand(
    Guid PostId,
    Guid? CareerId = null,
    string? Subject = null,
    string? Topic = null,
    string? Teacher = null,
    string? Message = null
);