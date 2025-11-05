using UpsaMe.UpsaMe.Domain.Enums;

namespace UpsaMe.UpsaMe.Domain.Entities;

/// <summary>
/// Representa una notificación dentro de la aplicación (in-app).
/// Puede ser informativa o asociada a una acción como solicitudes, mensajes, reportes, etc.
/// </summary>
public class Notification
{
    public Guid Id { get; set; }

    /// <summary>Usuario destinatario de la notificación.</summary>
    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    /// <summary>Título breve para mostrar en la app.</summary>
    public string Title { get; set; } = default!;

    /// <summary>Mensaje o cuerpo de la notificación.</summary>
    public string? Message { get; set; }

    /// <summary>Tipo de notificación (ej. ContactAccepted, NewMessage, etc.).</summary>
    public NotificationType Type { get; set; } = NotificationType.General;

    /// <summary>Datos adicionales en formato JSON, para payloads dinámicos.</summary>
    public string PayloadJson { get; set; } = "{}";

    /// <summary>Indica si el usuario ya la abrió o marcó como leída.</summary>
    public bool IsRead { get; set; }

    /// <summary>Fecha y hora en que fue creada.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Fecha y hora en que fue leída (si aplica).</summary>
    public DateTime? ReadAt { get; set; }

    /// <summary>Entidad relacionada opcional (ej. ContactRequest, Post, etc.).</summary>
    public Guid? RelatedEntityId { get; set; }

    /// <summary>Nombre de la entidad relacionada (solo informativo).</summary>
    public string? RelatedEntityType { get; set; }
}