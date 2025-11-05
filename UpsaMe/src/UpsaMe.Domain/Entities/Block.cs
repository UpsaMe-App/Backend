namespace UpsaMe.UpsaMe.Domain.Entities;

/// <summary>
/// Representa un bloqueo entre usuarios o aplicado por un administrador.
/// Puede ser temporal o permanente, y sirve tanto para moderación como para bloqueo personal.
/// </summary>
public class Block
{
    public Guid Id { get; set; }

    // === Relaciones principales ===

    /// <summary>Usuario que inicia el bloqueo (puede ser un usuario o un administrador).</summary>
    public Guid BlockerId { get; set; }
    public User Blocker { get; set; } = default!;

    /// <summary>Usuario que está siendo bloqueado.</summary>
    public Guid BlockedUserId { get; set; }
    public User BlockedUser { get; set; } = default!;

    // === Datos del bloqueo ===
    public string? Reason { get; set; }
    public string? Notes { get; set; }

    /// <summary>Fecha en que se creó el bloqueo.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Fecha hasta la cual el bloqueo sigue activo (si aplica).</summary>
    public DateTime? BlockUntilUtc { get; set; }

    /// <summary>Estado actual del bloqueo.</summary>
    public bool IsActive { get; set; } = true;

    // === Desbloqueo ===
    public DateTime? UnblockedAt { get; set; }
    public Guid? UnblockedBy { get; set; }
}