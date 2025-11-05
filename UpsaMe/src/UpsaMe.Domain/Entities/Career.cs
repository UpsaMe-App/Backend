namespace UpsaMe.UpsaMe.Domain.Entities;

/// <summary>
/// Representa una carrera universitaria dentro del sistema UPSAME.
/// Ejemplo: Ingeniería Informática Administrativa, Arquitectura, Derecho, etc.
/// </summary>
public class Career
{
    public Guid Id { get; set; }

    /// <summary>Nombre completo de la carrera.</summary>
    public string Name { get; set; } = default!;

    /// <summary>Slug único para URLs (ej: "ingenieria-informatica-administrativa").</summary>
    public string Slug { get; set; } = default!;

    /// <summary>Código corto interno o institucional (opcional). Ej: "INF-ADM".</summary>
    public string? Code { get; set; }

    /// <summary>Descripción general de la carrera (opcional).</summary>
    public string? Description { get; set; }

    /// <summary>Fecha de creación del registro.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Fecha de última modificación (opcional).</summary>
    public DateTime? UpdatedAt { get; set; }

    // Relaciones ------------------------------

    /// <summary>Usuarios asociados a esta carrera.</summary>
    public ICollection<User> Users { get; set; } = new List<User>();

    /// <summary>Publicaciones relacionadas a esta carrera.</summary>
    public ICollection<Post> Posts { get; set; } = new List<Post>();
}