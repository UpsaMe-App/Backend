using System.Linq;
using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Common.Pagination;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Domain.Enums;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Posts.Handlers;

/// <summary>
/// Lista posts visibles en el Home: estado Open, ordenados por fecha (recientes primero).
/// </summary>
public sealed class ListHomePostsHandler
{
    private readonly UpsaMeDbContext _db;

    public ListHomePostsHandler(UpsaMeDbContext db) => _db = db;

    public async Task<Result<PagedResult<Post>>> HandleAsync(int page, int pageSize, Guid? careerId, CancellationToken ct = default)
    {
        var q = _db.Posts
            .AsNoTracking()
            .Where(p => p.State == PostState.Open && p.DeletedAt == null);

        if (careerId.HasValue)
            q = q.Where(p => p.CareerId == careerId.Value);

        q = q
            .Include(p => p.Career)
            .Include(p => p.Author)
            .OrderByDescending(p => p.CreatedAt);

        var total = await q.CountAsync(ct);
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        var result = new PagedResult<Post>(items, total, page, pageSize);
        return Result<PagedResult<Post>>.Ok(result);
    }
}