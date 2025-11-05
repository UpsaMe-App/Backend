using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Threads.Commands;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Domain.Enums;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Threads.Handlers;

public sealed class OpenThreadIfNotExistsHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly ICurrentUserService _current;
    private readonly IDateTimeProvider _time;

    public OpenThreadIfNotExistsHandler(UpsaMeDbContext db, ICurrentUserService current, IDateTimeProvider time)
    {
        _db = db;
        _current = current;
        _time = time;
    }

    public async Task<Result<Guid>> HandleAsync(OpenThreadIfNotExistsCommand command, CancellationToken ct = default)
    {
        if (_current.UserId is null)
            return Result<Guid>.Fail("No autenticado.", "UNAUTHORIZED");

        var me = _current.UserId.Value;
        if (me == command.OtherUserId)
            return Result<Guid>.Fail("No puedes abrir un chat contigo mismo.", "VALIDATION");

        // Normalizamos el par (A,B) sin importar el orden
        var a = me;
        var b = command.OtherUserId;
        var min = a.CompareTo(b) < 0 ? a : b;
        var max = a.CompareTo(b) < 0 ? b : a;

        var existing = await _db.ChatThreads
            .FirstOrDefaultAsync(t =>
                t.ParticipantAId == min && t.ParticipantBId == max &&
                t.PostId == command.PostId && t.ContactRequestId == command.ContactRequestId, ct);

        if (existing is not null)
        {
            // Si estaba cerrado, reabrimos
            if (existing.State == ThreadState.Closed)
            {
                existing.State = ThreadState.Open;
                existing.UpdatedAt = _time.UtcNow;
                await _db.SaveChangesAsync(ct);
            }
            return Result<Guid>.Ok(existing.Id);
        }

        var thread = new ChatThread
        {
            Id = Guid.NewGuid(),
            ParticipantAId = min,
            ParticipantBId = max,
            PostId = command.PostId,
            ContactRequestId = command.ContactRequestId,
            State = ThreadState.Open,
            CreatedAt = _time.UtcNow,
            UpdatedAt = _time.UtcNow
        };

        _db.ChatThreads.Add(thread);
        await _db.SaveChangesAsync(ct);

        return Result<Guid>.Ok(thread.Id);
    }
}
