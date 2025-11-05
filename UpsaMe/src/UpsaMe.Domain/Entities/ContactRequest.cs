using UpsaMe.UpsaMe.Domain.Enums;

namespace UpsaMe.UpsaMe.Domain.Entities;

/// <summary>
/// Solicitud de contacto de un estudiante (“helper”) hacia el autor de un post.
/// Representa una posible colaboración o intercambio de enseñanza.
/// </summary>
public class ContactRequest
{
    public Guid Id { get; set; }

    public Guid PostId { get; set; }
    public Post Post { get; set; } = default!;

    public Guid HelperId { get; set; }
    public User Helper { get; set; } = default!;

    /// <summary>Mensaje opcional del helper al autor del post.</summary>
    public string? Message { get; set; }

    /// <summary>Estado actual de la solicitud (Pending, Accepted, Rejected, etc.).</summary>
    public ContactRequestState State { get; set; } = ContactRequestState.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    /// <summary>Fecha en que fue aceptada por el autor del post.</summary>
    public DateTime? AcceptedAt { get; set; }

    /// <summary>Fecha en que fue rechazada (si aplica).</summary>
    public DateTime? RejectedAt { get; set; }

    /// <summary>Motivo del rechazo (solo informativo, no público).</summary>
    public string? RejectReason { get; set; }
}