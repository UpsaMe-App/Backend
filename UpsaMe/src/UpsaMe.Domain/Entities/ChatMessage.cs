namespace UpsaMe.UpsaMe.Domain.Entities;

public class ChatMessage
{
    public Guid Id { get; set; }

    public Guid ThreadId { get; set; }
    public ChatThread Thread { get; set; } = default!;

    public Guid SenderId { get; set; }
    public User Sender { get; set; } = default!;

    // Tenías ambos: Content y Body. Conservo los dos.
    public string Content { get; set; } = default!;
    public string Body { get; set; } = default!;

    // Evitamos duplicar la propiedad; mantenemos un solo SentAt
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    public DateTime? SeenAt { get; set; }
}