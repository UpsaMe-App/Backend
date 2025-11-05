namespace UpsaMe.UpsaMe.Application.Features.ContactRequests.Queries;

/// <summary>
/// Consulta una solicitud de contacto por su Id.
/// </summary>
public sealed record GetContactRequestByIdQuery(Guid ContactRequestId);