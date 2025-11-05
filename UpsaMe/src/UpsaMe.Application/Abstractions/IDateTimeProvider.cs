namespace UpsaMe.UpsaMe.Application.Abstractions;

/// <summary>
/// Proveedor de tiempo para evitar DateTime.UtcNow estático en la lógica.
/// Facilita testear (se puede mockear).
/// </summary>
public interface IDateTimeProvider
{
    /// <summary>Fecha/hora actual en UTC.</summary>
    DateTime UtcNow { get; }

    /// <summary>Solo la fecha (UTC).</summary>
    DateOnly TodayUtc { get; }

    /// <summary>Convierte una hora UTC a una zona horaria específica.</summary>
    DateTime ToTimeZone(DateTime utc, string timeZoneId);
}