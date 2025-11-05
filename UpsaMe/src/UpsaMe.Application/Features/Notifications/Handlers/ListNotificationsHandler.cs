using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Pagination;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Notifications.Queries;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Notifications.Handlers;

/// <summary>
/// Devuelve las notificaciones del usuario actual con paginación.
/// </summary>
public sealed class ListNotificationsHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public ListNotificationsHandler(UpsaMeDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<Result<PagedResult<Notification>>> HandleAsync(
        ListNotificationsQuery query,
        CancellationToken ct = default)
    {
        if (_currentUser.UserId is null)
            return Result<PagedResult<Notification>>.Fail("No autenticado.", "UNAUTHORIZED");

        var me = _currentUser.UserId.Value;

        var q = _db.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == me);

        if (query.OnlyUnread)
            q = q.Where(n => !n.IsRead);

        q = q.OrderByDescending(n => n.CreatedAt);

        var (skip, take) = query.ToSkipTake();

        var total = await q.CountAsync(ct);
        var items = await q.Skip(skip).Take(take).ToListAsync(ct);

        var page = new PagedResult<Notification>(items, total, query.Page, query.PageSize);
        return Result<PagedResult<Notification>>.Ok(page);
    }
}