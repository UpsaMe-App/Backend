using UpsaMe.UpsaMe.Domain.Enums;

namespace UpsaMe.UpsaMe.Domain.Entities;

/// <summary>
/// Hilo de chat entre 2 usuarios (autor y helper) para un Post.
/// </summary>
public class ChatThread
{
    public Guid Id { get; set; }

    // Participantes (versión A)
    public Guid ParticipantAId { get; set; }
    public User ParticipantA { get; set; } = default!;
    
    
//estaba asii y lo borre por que me salia error con UpsaMe doble
    //public UpsaMe.UpsaMe.Domain.Enums.ThreadState State { get; set; } =
    //    UpsaMe.UpsaMe.Domain.Enums.ThreadState.Open;
    // 👇 Aquí está la línea corregida, con el namespace completo
    public UpsaMe.Domain.Enums.ThreadState State { get; set; } =
        UpsaMe.Domain.Enums.ThreadState.Open;

    // Participantes (versión B)
    public Guid ParticipantBId { get; set; }
    public User ParticipantB { get; set; } = default!;

    // Contexto Post (no-nullable como lo pasaste)
    public Guid PostId { get; set; }
    public Post Post { get; set; } = default!;

    // Duplicado de participantes (como pediste conservar)
    public Guid UserAId { get; set; }
    public User UserA { get; set; } = default!;

    public Guid UserBId { get; set; }
    public User UserB { get; set; } = default!;

    // ContactRequest opcional
    public Guid? ContactRequestId { get; set; }
    public ContactRequest? ContactRequest { get; set; }

    // Estado adicional
    public bool IsClosed { get; set; }
    public DateTime OpenedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }

    // Mensajes
    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}