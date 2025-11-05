namespace UpsaMe.UpsaMe.Application.Features.Threads.Commands;

/// <summary>
/// Envía un mensaje a un thread existente. El remitente se toma del contexto (ICurrentUserService).
/// </summary>
public sealed record SendMessageCommand(
    Guid ThreadId,                    // hilo destino
    string Content                    // texto del mensaje
);