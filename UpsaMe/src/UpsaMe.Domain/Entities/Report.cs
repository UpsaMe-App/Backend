using UpsaMe.UpsaMe.Domain.Enums;

namespace UpsaMe.UpsaMe.Domain.Entities;

public class Report
{
    public Guid Id { get; set; }

    // Quién reporta
    public Guid ReporterId { get; set; }
    public User? Reporter { get; set; }

    // A quién/qué reporta
    public Guid TargetId { get; set; }
    public ReportTargetType TargetType { get; set; }  // enum: User, Post, etc.

    // Contenido del reporte
    public string Reason { get; set; } = default!;
    public string? Description { get; set; }          // 👈 ESTA es la que falta

    // Estado del flujo
    public ReportState State { get; set; } = ReportState.Pending;
    public DateTime CreatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }

    // Acción tomada por el moderador (si aplica)
    public string? ActionTaken { get; set; }
    public string? Notes { get; set; }
}