namespace UpsaMe.UpsaMe.Application.Features.ContactRequests.Commands;

/// <summary>
/// Crea una solicitud de contacto sobre un Post. 
/// El usuario que “ofrece ayuda” será el usuario actual (desde ICurrentUserService).
/// </summary>
public sealed record CreateContactRequestCommand(
    Guid PostId,
    string? Message = null // nota opcional para el autor del post
);
