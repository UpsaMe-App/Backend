using UpsaMe.UpsaMe.Application.Common.Pagination;

namespace UpsaMe.UpsaMe.Application.Features.Careers.Queries;

/// <summary>
/// Lista de carreras con búsqueda opcional y paginación.
/// </summary>
public sealed class ListCareersQuery : PagedRequest
{
    /// <summary>Texto a buscar por nombre o código. Opcional.</summary>
    public string? Search { get; init; }
}