namespace UpsaMe.UpsaMe.Application.Features.ContactRequests.Commands;

/// <summary>
/// Acepta una solicitud de contacto. 
/// Solo puede ejecutarlo el autor del Post al que pertenece la solicitud.
/// </summary>
public sealed record AcceptContactRequestCommand(
    Guid ContactRequestId
);