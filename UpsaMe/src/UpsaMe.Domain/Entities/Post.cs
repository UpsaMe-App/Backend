using UpsaMe.UpsaMe.Domain.Enums;

namespace UpsaMe.UpsaMe.Domain.Entities;

/// <summary>
/// Publicación (“notita”) del Home con la necesidad del estudiante.
/// </summary>
public class Post
{
    public Guid Id { get; set; }

    // Autor
    public Guid AuthorId { get; set; }
    public User Author { get; set; } = default!;

    // Carrera (opcional)
    public Guid? CareerId { get; set; }
    public Career? Career { get; set; }

    /// <summary>Snapshot del semestre del autor al crear el post.</summary>
    public string SemesterSnapshot { get; set; } = default!;

    // Contenido principal
    public string Subject { get; set; } = default!;   // Materia
    public string Topic { get; set; } = default!;     // Tema específico
    public string Teacher { get; set; } = default!;   // Docente
    public string? Message { get; set; }              // Texto libre opcional

    // Estado del ciclo de vida
    public PostState State { get; set; } = PostState.Open;

    /// <summary>Indica si se detectó lenguaje inapropiado al crear el post.</summary>
    public bool BadWordsFlag { get; set; }

    // Auditoría
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    // Datos de cierre de trato (CloseDeal)
    public string? ClosedNotes { get; set; }
    public Guid? ClosedByContactRequestId { get; set; }
    public Guid? ClosedByThreadId { get; set; }

    // Navegaciones
    public ICollection<ContactRequest> ContactRequests { get; set; } = new List<ContactRequest>();
    public ICollection<ChatThread> Threads { get; set; } = new List<ChatThread>();
    public ICollection<PostModerationLog> ModerationLogs { get; set; } = new List<PostModerationLog>();
    public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
}