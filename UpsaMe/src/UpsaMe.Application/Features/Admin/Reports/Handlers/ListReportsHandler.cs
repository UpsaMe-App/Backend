using UpsaMe.UpsaMe.Application.Common.Pagination;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Admin.Reports.Queries;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Admin.Reports.Handlers;

public sealed class ListReportsHandler
{
    private readonly UpsaMeDbContext _db;

    public ListReportsHandler(UpsaMeDbContext db)
    {
        _db = db;
    }

    public async Task<Result<PagedResult<Report>>> HandleAsync(ListReportsQuery query, CancellationToken ct = default)
    {
        var reports = _db.Reports.AsQueryable();

        if (!string.IsNullOrEmpty(query.State))
            reports = reports.Where(r => r.State.ToString() == query.State);

        var (skip, take) = query.ToSkipTake();

        var total = await Task.Run(() => reports.Count(), ct);
        var items = await Task.Run(() => reports
            .OrderByDescending(r => r.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToList(), ct);

        return Result<PagedResult<Report>>.Ok(new PagedResult<Report>(items, total, query.Page, query.PageSize));
    }
}