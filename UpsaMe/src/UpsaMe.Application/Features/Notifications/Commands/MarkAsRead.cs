namespace UpsaMe.UpsaMe.Application.Features.Notifications.Commands;

/// <summary>
/// Marca una notificación como leída.
/// </summary>
public sealed record MarkAsReadCommand(Guid NotificationId);