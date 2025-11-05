using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Ratings.Queries;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Ratings.Handlers;

public sealed class GetUserAverageRatingHandler
{
    private readonly UpsaMeDbContext _db;

    public GetUserAverageRatingHandler(UpsaMeDbContext db) => _db = db;

    public async Task<Result<decimal>> HandleAsync(GetUserAverageRatingQuery query, CancellationToken ct = default)
    {
        var any = await _db.Ratings.AnyAsync(r => r.TargetUserId == query.UserId, ct);
        if (!any) return Result<decimal>.Ok(0m);

        var avg = await _db.Ratings
            .Where(r => r.TargetUserId == query.UserId)
            .AverageAsync(r => (double)r.Stars, ct);

        return Result<decimal>.Ok(Math.Round((decimal)avg, 2));
    }
}