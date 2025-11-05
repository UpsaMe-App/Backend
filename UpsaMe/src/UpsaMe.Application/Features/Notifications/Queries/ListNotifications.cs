using UpsaMe.UpsaMe.Application.Common.Pagination;

namespace UpsaMe.UpsaMe.Application.Features.Notifications.Queries;

/// <summary>
/// Lista notificaciones del usuario actual, con opción de solo-no-leídas, y paginación.
/// </summary>
public sealed class ListNotificationsQuery : PagedRequest
{
    /// <summary>Si es true, retorna únicamente notificaciones no leídas.</summary>
    public bool OnlyUnread { get; init; } = false;
}