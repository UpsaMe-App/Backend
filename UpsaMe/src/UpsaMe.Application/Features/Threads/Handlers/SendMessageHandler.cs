using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Threads.Commands;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Domain.Enums;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Threads.Handlers;

public sealed class SendMessageHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly ICurrentUserService _current;
    private readonly IDateTimeProvider _time;
    private readonly OnNewMessageHandler _onNewMessage;

    public SendMessageHandler(
        UpsaMeDbContext db,
        ICurrentUserService current,
        IDateTimeProvider time,
        OnNewMessageHandler onNewMessage)
    {
        _db = db;
        _current = current;
        _time = time;
        _onNewMessage = onNewMessage;
    }

    public async Task<Result<Guid>> HandleAsync(SendMessageCommand command, CancellationToken ct = default)
    {
        if (_current.UserId is null)
            return Result<Guid>.Fail("No autenticado.", "UNAUTHORIZED");

        if (string.IsNullOrWhiteSpace(command.Content))
            return Result<Guid>.Fail("El mensaje no puede estar vacío.", "VALIDATION");

        var me = _current.UserId.Value;

        var thread = await _db.ChatThreads.FirstOrDefaultAsync(t => t.Id == command.ThreadId, ct);
        if (thread is null) return Result<Guid>.Fail("Thread no encontrado.", "NOT_FOUND");

        var isParticipant = thread.ParticipantAId == me || thread.ParticipantBId == me;
        if (!isParticipant) return Result<Guid>.Fail("No participas en este thread.", "FORBIDDEN");

        if (thread.State != ThreadState.Open)
            return Result<Guid>.Fail("El thread no está abierto.", "INVALID_STATE");

        var msg = new ChatMessage
        {
            Id = Guid.NewGuid(),
            ThreadId = thread.Id,
            SenderId = me,
            Content = command.Content.Trim(),
            SentAt = _time.UtcNow
        };

        _db.ChatMessages.Add(msg);

        // Actualizamos actividad del thread
        thread.UpdatedAt = _time.UtcNow;
        await _db.SaveChangesAsync(ct);

        // Notificar al otro participante (best-effort)
        var recipientId = thread.ParticipantAId == me ? thread.ParticipantBId : thread.ParticipantAId;
        _ = await _onNewMessage.HandleAsync(thread.Id, me, recipientId, msg.Content, ct);

        return Result<Guid>.Ok(msg.Id);
    }
}
