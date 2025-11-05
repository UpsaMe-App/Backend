using System.ComponentModel.DataAnnotations;

namespace UpsaMe.UpsaMe.Api.Requests;

/// <summary>
/// Body opcional para aceptar una solicitud de contacto.
/// Úsalo si NO pasas el {id} en la ruta.
/// </summary>
public sealed record AcceptContactRequest(
    [Required] Guid ContactRequestId
);