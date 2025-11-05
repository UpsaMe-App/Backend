using UpsaMe.UpsaMe.Domain.Enums;

namespace UpsaMe.UpsaMe.Application.Features.Admin.Reports.Commands;

public sealed record CreateReportCommand(
    Guid ReporterId,
    Guid TargetId,
    ReportTargetType TargetType,   // <-- enum, no string
    string Reason,
    string? Description = null     // <-- nombre igual que en la entidad
);