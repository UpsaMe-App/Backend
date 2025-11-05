using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Threads.Handlers;

public sealed class GetThreadHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly ICurrentUserService _current;

    public GetThreadHandler(UpsaMeDbContext db, ICurrentUserService current)
    {
        _db = db;
        _current = current;
    }

    public async Task<Result<ChatThread>> HandleAsync(Guid threadId, CancellationToken ct = default)
    {
        if (_current.UserId is null)
            return Result<ChatThread>.Fail("No autenticado.", "UNAUTHORIZED");

        var t = await _db.ChatThreads
            .Include(x => x.Messages.OrderByDescending(m => m.SentAt).Take(100)) // últimas 100
            .FirstOrDefaultAsync(x => x.Id == threadId, ct);

        if (t is null) return Result<ChatThread>.Fail("Thread no encontrado.", "NOT_FOUND");

        var me = _current.UserId.Value;
        var isParticipant = t.ParticipantAId == me || t.ParticipantBId == me;
        if (!isParticipant) return Result<ChatThread>.Fail("No participas en este thread.", "FORBIDDEN");

        return Result<ChatThread>.Ok(t);
    }
}