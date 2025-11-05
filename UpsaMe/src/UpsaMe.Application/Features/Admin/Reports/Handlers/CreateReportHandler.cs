using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Admin.Reports.Commands;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Domain.Enums;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Admin.Reports.Handlers;

public sealed class CreateReportHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly IDateTimeProvider _time;

    public CreateReportHandler(UpsaMeDbContext db, IDateTimeProvider time)
    {
        _db = db;
        _time = time;
    }

    public async Task<Result<Guid>> HandleAsync(CreateReportCommand command, CancellationToken ct = default)
    {
        var report = new Report
        {
            Id = Guid.NewGuid(),
            ReporterId = command.ReporterId,
            TargetId = command.TargetId,
            TargetType = command.TargetType,     // enum directo
            Reason = command.Reason,
            Description = command.Description,   // nombre correcto
            State = ReportState.Pending,
            CreatedAt = _time.UtcNow
        };

        _db.Reports.Add(report);
        await _db.SaveChangesAsync(ct);

        return Result<Guid>.Ok(report.Id);
    }
}