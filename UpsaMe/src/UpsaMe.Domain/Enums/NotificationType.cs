namespace UpsaMe.UpsaMe.Domain.Enums;

/// <summary>
/// Tipos de notificaciones que pueden generarse en el sistema.
/// </summary>
public enum NotificationType
{
    /// <summary>Mensajes generales del sistema o administrativos.</summary>
    System = 0,

    /// <summary>Una persona te envió una solicitud de contacto.</summary>
    ContactRequestReceived = 1,

    /// <summary>Tu solicitud de contacto fue aceptada.</summary>
    ContactAccepted = 2,

    /// <summary>Tu solicitud de contacto fue rechazada.</summary>
    ContactRejected = 3,

    /// <summary>Nuevo mensaje recibido en un chat.</summary>
    MessageReceived = 4,

    /// <summary>Trato cerrado o tarea completada entre usuarios.</summary>
    DealClosed = 5,

    /// <summary>Recibiste una calificación o reseña.</summary>
    RatingReceived = 6,

    /// <summary>Un reporte que hiciste fue resuelto.</summary>
    ReportResolved = 7,

    /// <summary>Notificación general (fallback por defecto).</summary>
    General = 99
}