using System.ComponentModel.DataAnnotations;

namespace UpsaMe.UpsaMe.Api.Requests;

/// <summary>
/// Crea una solicitud de contacto hacia el autor de un post.
/// Si tu endpoint usa la ruta /posts/{postId}/contact-requests, este body no es necesario.
/// </summary>
public sealed record CreateContactRequest(
    [Required] Guid PostId
);