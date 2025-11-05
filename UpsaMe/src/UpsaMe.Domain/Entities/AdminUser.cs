using UpsaMe.UpsaMe.Domain.Enums;

namespace UpsaMe.UpsaMe.Domain.Entities;

/// <summary>Relación de privilegios para usuarios administradores.</summary>
public class AdminUser
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public AdminRole Role { get; set; } = AdminRole.Moderator;
    public DateTime GrantedAt { get; set; } = DateTime.UtcNow;
    public DateTime? RevokedAt { get; set; }
}