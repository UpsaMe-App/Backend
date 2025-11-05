using UpsaMe.UpsaMe.Application.Common.Pagination;

namespace UpsaMe.UpsaMe.Application.Features.Posts.Queries;

/// <summary>
/// Lista de posts visibles en el Home (estado Open), con paginación y filtro opcional por carrera.
/// </summary>
public sealed class ListHomePostsQuery : PagedRequest
{
    /// <summary>Filtra por carrera (opcional).</summary>
    public Guid? CareerId { get; init; }
}