namespace UpsaMe.UpsaMe.Domain.Entities;

/// <summary>
/// Calificación entre pares, creada después de cerrar un trato.
/// </summary>
public class Rating
{
    public Guid Id { get; set; }

    // === Usuario que emite la calificación ===
    public Guid AuthorId { get; set; }
    public User Author { get; set; } = default!;

    // === Usuario que recibe la calificación ===
    public Guid TargetUserId { get; set; }
    public User TargetUser { get; set; } = default!;

    // === Contexto de origen (opcional) ===
    public Guid? PostId { get; set; }          // Post que originó la interacción
    public Post? Post { get; set; }

    // === Detalle de la calificación ===
    public int Stars { get; set; }             // 1..5
    public string? Comment { get; set; }       // Comentario opcional

    // === Auditoría ===
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}