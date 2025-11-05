namespace UpsaMe.UpsaMe.Application.Abstractions;

/// <summary>
/// Notificaciones dentro de la app (in-app). La implementación decide si persiste, envía SignalR, etc.
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Envía/Registra una notificación para un usuario.
    /// <param name="userId">Destino</param>
    /// <param name="type">Tipo lógico (ej: "ContactRequestCreated", "MessageReceived")</param>
    /// <param name="payloadJson">Carga útil en JSON (pequeña)</param>
    /// </summary>
    Task<Guid> NotifyAsync(Guid userId, string type, string payloadJson, CancellationToken ct = default);

    /// <summary>Marca una notificación como leída.</summary>
    Task MarkAsReadAsync(Guid notificationId, CancellationToken ct = default);

    /// <summary>Marca todas las notificaciones del usuario como leídas.</summary>
    Task MarkAllAsReadAsync(Guid userId, CancellationToken ct = default);
}