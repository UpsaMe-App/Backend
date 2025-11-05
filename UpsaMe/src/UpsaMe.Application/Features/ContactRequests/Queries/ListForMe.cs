namespace UpsaMe.UpsaMe.Application.Features.ContactRequests.Queries;

/// <summary>
/// Lista las solicitudes de contacto que me involucran (como autor del post o como helper).
/// El handler actual no requiere parámetros.
/// </summary>
public sealed class ListForMeQuery
{
    // Si más adelante quieres filtrar por estado o paginar, puedes agregar:
    // public string? State { get; init; }
    // public int? Limit { get; init; } = 200;
}