using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Posts.Commands;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Posts.Handlers;

public sealed class DeletePostHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _time;

    public DeletePostHandler(UpsaMeDbContext db, ICurrentUserService currentUser, IDateTimeProvider time)
    {
        _db = db;
        _currentUser = currentUser;
        _time = time;
    }

    public async Task<Result> HandleAsync(DeletePostCommand command, CancellationToken ct = default)
    {
        if (_currentUser.UserId is null)
            return Result.Fail("No autenticado.", "UNAUTHORIZED");

        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == command.PostId, ct);
        if (post is null) return Result.Fail("Post no encontrado.", "NOT_FOUND");

        if (post.AuthorId != _currentUser.UserId.Value)
            return Result.Fail("No eres el autor del post.", "FORBIDDEN");

        if (command.Hard)
        {
            _db.Posts.Remove(post);
        }
        else
        {
            post.DeletedAt = _time.UtcNow; // soft-delete (ya tienes HasQueryFilter en User, puedes añadirlo en Post si quieres)
            post.State = Domain.Enums.PostState.Deleted;
            post.UpdatedAt = _time.UtcNow;
        }

        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}