using UpsaMe.UpsaMe.Application.Common.Pagination;

namespace UpsaMe.UpsaMe.Application.Features.Threads.Queries;

/// <summary>
/// Consulta para listar todos los threads donde participa el usuario actual,
/// con soporte de paginación.
/// </summary>
public sealed class ListThreadsQuery : PagedRequest
{
    /// <summary>Permite filtrar por texto en el último mensaje o nombre del otro usuario (opcional).</summary>
    public string? Search { get; init; }
}