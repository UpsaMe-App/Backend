using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Common.Pagination;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Ratings.Queries;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Ratings.Handlers;

public sealed class ListUserRatingsHandler
{
    private readonly UpsaMeDbContext _db;

    public ListUserRatingsHandler(UpsaMeDbContext db) => _db = db;

    public async Task<Result<PagedResult<Rating>>> HandleAsync(ListUserRatingsQuery query, CancellationToken ct = default)
    {
        var q = _db.Ratings
            .AsNoTracking()
            .Include(r => r.Author)
            .Where(r => r.TargetUserId == query.UserId)
            .OrderByDescending(r => r.CreatedAt);

        var (skip, take) = query.ToSkipTake();

        var total = await q.CountAsync(ct);
        var items = await q.Skip(skip).Take(take).ToListAsync(ct);

        var page = new PagedResult<Rating>(items, total, query.Page, query.PageSize);
        return Result<PagedResult<Rating>>.Ok(page);
    }
}