namespace UpsaMe.UpsaMe.Domain.Entities;

/// <summary>Métricas agregadas del usuario.</summary>
public class UserStats
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public int NumberOfAgreements { get; set; } // “Número de acuerdos”
    public int NumberOfClasses { get; set; }    // “Número de clases” (veces que enseñó)
    public double AverageResponseMinutes { get; set; } // velocidad de respuesta
    public DateTime? LastActiveAt { get; set; }
}