using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Posts.Commands;
using UpsaMe.UpsaMe.Domain.Enums;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Posts.Handlers;

public sealed class CloseDealHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _time;

    public CloseDealHandler(UpsaMeDbContext db, ICurrentUserService currentUser, IDateTimeProvider time)
    {
        _db = db;
        _currentUser = currentUser;
        _time = time;
    }

    public async Task<Result> HandleAsync(CloseDealCommand command, CancellationToken ct = default)
    {
        if (_currentUser.UserId is null)
            return Result.Fail("No autenticado.", "UNAUTHORIZED");

        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == command.PostId, ct);
        if (post is null) return Result.Fail("Post no encontrado.", "NOT_FOUND");

        if (post.AuthorId != _currentUser.UserId.Value)
            return Result.Fail("Solo el autor puede cerrar el trato.", "FORBIDDEN");

        if (post.State == PostState.Closed)
            return Result.Ok(); // idempotente

        if (post.State != PostState.Open)
            return Result.Fail("El post no está en estado abierto.", "INVALID_STATE");

        post.State = PostState.Closed;
        post.UpdatedAt = _time.UtcNow;
        post.ClosedAt = _time.UtcNow;
        post.ClosedNotes = command.Notes;
        post.ClosedByContactRequestId = command.ContactRequestId;
        post.ClosedByThreadId = command.ThreadId;

        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}