using UpsaMe.UpsaMe.Application.Common.Pagination;

namespace UpsaMe.UpsaMe.Application.Features.Admin.Reports.Queries;

/// <summary>
/// Consulta para listar reportes con paginación.
/// </summary>
public sealed class ListReportsQuery : PagedRequest
{
    /// <summary>Filtra por estado ("Pending", "Resolved") opcionalmente.</summary>
    public string? State { get; init; }
}