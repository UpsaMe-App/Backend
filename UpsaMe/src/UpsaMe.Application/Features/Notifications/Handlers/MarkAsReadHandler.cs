using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Notifications.Commands;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Notifications.Handlers;

/// <summary>
/// Marca como leída una notificación del usuario actual.
/// </summary>
public sealed class MarkAsReadHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _time;

    public MarkAsReadHandler(UpsaMeDbContext db, ICurrentUserService currentUser, IDateTimeProvider time)
    {
        _db = db;
        _currentUser = currentUser;
        _time = time;
    }

    public async Task<Result> HandleAsync(MarkAsReadCommand command, CancellationToken ct = default)
    {
        if (_currentUser.UserId is null)
            return Result.Fail("No autenticado.", "UNAUTHORIZED");

        var me = _currentUser.UserId.Value;

        var notif = await _db.Notifications
            .FirstOrDefaultAsync(n => n.Id == command.NotificationId && n.UserId == me, ct);

        if (notif is null)
            return Result.Fail("Notificación no encontrada.", "NOT_FOUND");

        if (!notif.IsRead)
        {
            notif.IsRead = true;
            notif.ReadAt = _time.UtcNow;
            await _db.SaveChangesAsync(ct);
        }

        return Result.Ok();
    }
}