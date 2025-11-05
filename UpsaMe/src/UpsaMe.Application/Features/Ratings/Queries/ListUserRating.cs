using UpsaMe.UpsaMe.Application.Common.Pagination;

namespace UpsaMe.UpsaMe.Application.Features.Ratings.Queries;

/// <summary>Lista de calificaciones recibidas por un usuario.</summary>
public sealed class ListUserRatingsQuery : PagedRequest
{
    public Guid UserId { get; init; }
}