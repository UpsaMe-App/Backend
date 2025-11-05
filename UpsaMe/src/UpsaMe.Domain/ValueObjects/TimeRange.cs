using UpsaMe.UpsaMe.Domain.Exceptions;

namespace UpsaMe.UpsaMe.Domain.ValueObjects;

/// <summary>
/// Representa un rango horario de inicio y fin (UTC).
/// </summary>
public readonly struct TimeRange
{
    public DateTime Start { get; }
    public DateTime End { get; }

    public TimeRange(DateTime start, DateTime end)
    {
        if (end <= start)
            throw new DomainException("INVALID_TIMERANGE", "La hora final debe ser posterior a la inicial.");

        Start = DateTime.SpecifyKind(start, DateTimeKind.Utc);
        End = DateTime.SpecifyKind(end, DateTimeKind.Utc);
    }

    /// <summary>
    /// Duración total en minutos.
    /// </summary>
    public double TotalMinutes => (End - Start).TotalMinutes;

    public bool Overlaps(TimeRange other)
        => Start < other.End && End > other.Start;

    public override string ToString() => $"{Start:HH:mm} - {End:HH:mm} UTC";

    public static bool operator ==(TimeRange a, TimeRange b) => a.Equals(b);
    public static bool operator !=(TimeRange a, TimeRange b) => !a.Equals(b);

    public override bool Equals(object? obj)
        => obj is TimeRange range && Start == range.Start && End == range.End;

    public override int GetHashCode() => HashCode.Combine(Start, End);
}