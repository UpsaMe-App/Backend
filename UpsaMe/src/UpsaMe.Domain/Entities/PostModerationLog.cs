using UpsaMe.UpsaMe.Domain.Enums;

namespace UpsaMe.UpsaMe.Domain.Entities;

/// <summary>Bitácora de moderación de un Post.</summary>
public class PostModerationLog
{
    public Guid Id { get; set; }
    public Guid PostId { get; set; }
    public Post Post { get; set; } = default!;

    public Guid? ModeratorId { get; set; } // puede ser AdminUser.UserId si usas usuario normal con rol admin
    public string? ModeratorName { get; set; } // opcional para snapshot

    public ModerationAction Action { get; set; }
    public string Reason { get; set; } = default!;

    /// <summary>Snapshot del post o campos relevantes para auditoría.</summary>
    public string SnapshotJson { get; set; } = "{}";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}