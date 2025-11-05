using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Admin.Reports.Commands;
using UpsaMe.UpsaMe.Domain.Enums;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Admin.Reports.Handlers;

public sealed class ResolveReportHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly IDateTimeProvider _time;

    public ResolveReportHandler(UpsaMeDbContext db, IDateTimeProvider time)
    {
        _db = db;
        _time = time;
    }

    public async Task<Result> HandleAsync(ResolveReportCommand command, CancellationToken ct = default)
    {
        var report = await _db.Reports.FindAsync(new object[] { command.ReportId }, ct);
        if (report is null)
            return Result.Fail("Reporte no encontrado", "NOT_FOUND");

        report.State = ReportState.Resolved;
        report.ActionTaken = command.ActionTaken;
        report.Notes = command.Notes;
        report.ResolvedAt = _time.UtcNow;

        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}