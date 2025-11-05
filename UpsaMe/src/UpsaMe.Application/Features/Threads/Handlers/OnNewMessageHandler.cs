using System.Text.Json;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Domain.Enums;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Threads.Handlers;

/// <summary>
/// Maneja efectos colaterales de un nuevo mensaje (p. ej., notificación in-app).
/// </summary>
public sealed class OnNewMessageHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly INotificationService? _notifications;

    public OnNewMessageHandler(UpsaMeDbContext db, INotificationService? notifications = null)
    {
        _db = db;
        _notifications = notifications;
    }

    public async Task<Result> HandleAsync(Guid threadId, Guid senderId, Guid recipientId, string preview, CancellationToken ct = default)
    {
        // Guarda una notificación (opcional)
        if (_notifications is not null)
        {
            var payload = JsonSerializer.Serialize(new { threadId, senderId, preview });
            await _notifications.SendAsync(new Notification
            {
                Id = Guid.NewGuid(),
                UserId = recipientId,
                Title = "Nuevo mensaje",
                Message = preview.Length > 120 ? preview[..120] + "…" : preview,
                Type = NotificationType.MessageReceived,
                PayloadJson = payload,
                CreatedAt = DateTime.UtcNow
            }, ct);
        }

        return Result.Ok();
    }
}