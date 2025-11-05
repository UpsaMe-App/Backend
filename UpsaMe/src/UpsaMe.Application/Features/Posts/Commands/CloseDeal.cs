namespace UpsaMe.UpsaMe.Application.Features.Posts.Commands;

/// <summary>
/// Cierra el trato de un Post (match logrado) y lo pasa a estado cerrado.
/// Puede opcionalmente enlazarse a una ContactRequest/Thread para auditoría.
/// </summary>
public sealed record CloseDealCommand(
    Guid PostId,
    Guid? ContactRequestId = null,
    Guid? ThreadId = null,
    string? Notes = null
);