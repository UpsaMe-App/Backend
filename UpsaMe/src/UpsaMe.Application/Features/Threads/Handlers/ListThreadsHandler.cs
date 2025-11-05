using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Pagination;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Infrastructure.Persistence;
using System.Linq;

namespace UpsaMe.UpsaMe.Application.Features.Threads.Handlers;

public sealed class ListThreadsHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly ICurrentUserService _current;

    public ListThreadsHandler(UpsaMeDbContext db, ICurrentUserService current)
    {
        _db = db;
        _current = current;
    }

    /// <summary>Lista los threads donde participa el usuario actual.</summary>
    public async Task<Result<PagedResult<ChatThread>>> HandleAsync(int page, int pageSize, CancellationToken ct = default)
    {
        if (_current.UserId is null)
            return Result<PagedResult<ChatThread>>.Fail("No autenticado.", "UNAUTHORIZED");

        var me = _current.UserId.Value;

        var q = _db.ChatThreads
            .AsNoTracking()
            .Include(x => x.Messages.OrderByDescending(m => m.SentAt).Take(1)) // último mensaje
            .Where(x => x.ParticipantAId == me || x.ParticipantBId == me)
            .OrderByDescending(x => x.UpdatedAt ?? x.CreatedAt);

        var total = await q.CountAsync(ct);
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        var pageObj = new PagedResult<ChatThread>(items, total, page, pageSize);
        return Result<PagedResult<ChatThread>>.Ok(pageObj);
    }
}