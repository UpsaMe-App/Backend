namespace UpsaMe.UpsaMe.Domain.Entities;

/// <summary>Auditoría general de acciones en el sistema.</summary>
public class AuditLog
{
    public Guid Id { get; set; }

    public Guid? UserId { get; set; }
    public User? User { get; set; }

    public string EntityType { get; set; } = default!; // ej. "Post", "User", "ChatMessage"
    public Guid? EntityId { get; set; }

    public string Action { get; set; } = default!;     // ej. "Create", "Update", "Delete", "CloseDeal"
    public string DataJson { get; set; } = "{}";       // cambios o payload

    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}