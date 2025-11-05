namespace UpsaMe.UpsaMe.Domain.Entities;

/// <summary>Disponibilidad horaria propuesta por un usuario.</summary>
public class AvailabilitySlot
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }

    /// <summary>Marcar si es un slot recurrente (ej. semanal).</summary>
    public bool IsRecurring { get; set; }
    public string? RecurrenceRule { get; set; } // iCal RRULE si lo usas
}