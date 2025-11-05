using System.Linq; // 👈 necesario para Where/OrderBy/Skip/Take
using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Common.Pagination;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Careers.Queries;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Careers.Handlers;

/// <summary>
/// Lista carreras con filtro opcional por texto y paginación.
/// </summary>
public sealed class ListCareersHandler
{
    private readonly UpsaMeDbContext _db;

    public ListCareersHandler(UpsaMeDbContext db) => _db = db;

    public async Task<Result<PagedResult<Career>>> HandleAsync(ListCareersQuery query, CancellationToken ct = default)
    {
        var q = _db.Careers.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();

            // Provider-agnóstico: EF.Functions.Like
            q = q.Where(c =>
                EF.Functions.Like(c.Name, $"%{term}%") ||
                (c.Code != null && EF.Functions.Like(c.Code, $"%{term}%")) ||
                (c.Slug != null && EF.Functions.Like(c.Slug, $"%{term}%"))
            );
        }

        q = q.OrderBy(c => c.Name);

        var (skip, take) = query.ToSkipTake();
        var total = await q.CountAsync(ct);
        var items = await q.Skip(skip).Take(take).ToListAsync(ct);

        var page = new PagedResult<Career>(items, total, query.Page, query.PageSize);
        return Result<PagedResult<Career>>.Ok(page);
    }
}