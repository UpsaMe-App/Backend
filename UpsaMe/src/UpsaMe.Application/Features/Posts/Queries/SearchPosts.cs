using UpsaMe.UpsaMe.Application.Common.Pagination;

namespace UpsaMe.UpsaMe.Application.Features.Posts.Queries;

/// <summary>
/// Búsqueda por texto en Subject/Topic/Teacher, con paginación y filtro opcional por carrera.
/// </summary>
public sealed class SearchPostsQuery : PagedRequest
{
    /// <summary>Término de búsqueda (opcional).</summary>
    public string? Term { get; init; }

    /// <summary>Filtra por carrera (opcional).</summary>
    public Guid? CareerId { get; init; }
}