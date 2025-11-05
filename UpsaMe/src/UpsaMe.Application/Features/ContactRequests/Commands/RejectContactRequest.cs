namespace UpsaMe.UpsaMe.Application.Features.ContactRequests.Commands;

/// <summary>
/// Rechaza una solicitud de contacto. 
/// Solo puede ejecutarlo el autor del Post al que pertenece la solicitud.
/// </summary>
public sealed record RejectContactRequestCommand(
    Guid ContactRequestId,
    string? Reason = null // motivo opcional (no se muestra públicamente)
);