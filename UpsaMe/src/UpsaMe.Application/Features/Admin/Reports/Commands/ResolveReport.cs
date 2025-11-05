namespace UpsaMe.UpsaMe.Application.Features.Admin.Reports.Commands;

/// <summary>
/// Comando usado por administradores/moderadores para resolver un reporte.
/// </summary>
public sealed record ResolveReportCommand(
    Guid ReportId,
    string ActionTaken,    // e.g., "UserBlocked", "PostDeleted", "NoAction"
    string? Notes = null   // observaciones del moderador
);