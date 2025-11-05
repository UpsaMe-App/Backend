namespace UpsaMe.UpsaMe.Application.Features.Threads.Notifications;

/// <summary>
/// Evento/Notificación de dominio que representa la llegada de un nuevo mensaje
/// en un thread de chat. Usado para disparar acciones secundarias como notificaciones,
/// actualizaciones de UI, o logs de auditoría.
/// </summary>
public sealed class OnNewMessage
{
    /// <summary>Identificador del thread donde ocurrió el mensaje.</summary>
    public Guid ThreadId { get; init; }

    /// <summary>Usuario que envió el mensaje.</summary>
    public Guid SenderId { get; init; }

    /// <summary>Usuario que debe recibir el mensaje.</summary>
    public Guid RecipientId { get; init; }

    /// <summary>Contenido del mensaje (texto plano).</summary>
    public string Content { get; init; } = default!;

    /// <summary>Hora UTC de envío.</summary>
    public DateTime SentAtUtc { get; init; } = DateTime.UtcNow;
}