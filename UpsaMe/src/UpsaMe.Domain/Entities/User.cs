using Email = UpsaMe.UpsaMe.Domain.ValueObjects.Email;

namespace UpsaMe.UpsaMe.Domain.Entities;

public class User
{
    public Guid Id { get; set; }

    // === Datos básicos ===
    public string FullName { get; set; } = default!;
    public Email InstitutionalEmail { get; set; } = default!;
    public string? Phone { get; set; }
    public string? PhotoUrl { get; set; }

    // === Relación académica ===
    public Guid? CareerId { get; set; }
    public Career? Career { get; set; }

    /// <summary>Valores: "1".."10" o "otro".</summary>
    public string Semester { get; set; } = "otro";

    // === Estadísticas / ratings ===
    public decimal AverageRating { get; set; }
    public Guid? StatsId { get; set; }
    public UserStats? Stats { get; set; }

    // === Moderación / bloqueo ===
    /// <summary>Indica si el usuario está actualmente bloqueado.</summary>
    public bool IsBlocked { get; set; }

    /// <summary>Fecha hasta la cual el bloqueo sigue vigente (puede ser null).</summary>
    public DateTime? BlockedUntil { get; set; }

    // === Tiempos de registro ===
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; } // Soft delete

    // === Relaciones de navegación ===
    public ICollection<Skill> Skills { get; set; } = new List<Skill>();
    public ICollection<Post> AuthoredPosts { get; set; } = new List<Post>();
    public ICollection<Rating> RatingsGiven { get; set; } = new List<Rating>();
    public ICollection<Rating> RatingsReceived { get; set; } = new List<Rating>();

    // Bloqueos relacionados
    public ICollection<Block> BlocksInitiated { get; set; } = new List<Block>(); // bloqueos realizados por el usuario (si es admin)
    public ICollection<Block> BlocksReceived { get; set; } = new List<Block>();  // bloqueos que ha recibido
}
