using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Posts.Commands;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Posts.Handlers;

public sealed class UpdatePostHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _time;
    private readonly IProfanityService? _profanity;

    public UpdatePostHandler(UpsaMeDbContext db, ICurrentUserService currentUser, IDateTimeProvider time, IProfanityService? profanity = null)
    {
        _db = db;
        _currentUser = currentUser;
        _time = time;
        _profanity = profanity;
    }

    public async Task<Result> HandleAsync(UpdatePostCommand command, CancellationToken ct = default)
    {
        if (_currentUser.UserId is null)
            return Result.Fail("No autenticado.", "UNAUTHORIZED");

        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == command.PostId, ct);
        if (post is null) return Result.Fail("Post no encontrado.", "NOT_FOUND");
        if (post.AuthorId != _currentUser.UserId.Value)
            return Result.Fail("No eres el autor del post.", "FORBIDDEN");

        // Aplica cambios solo si vienen con valor
        if (command.CareerId.HasValue) post.CareerId = command.CareerId;
        if (command.Subject is not null) post.Subject = command.Subject.Trim();
        if (command.Topic is not null) post.Topic = command.Topic.Trim();
        if (command.Teacher is not null) post.Teacher = command.Teacher.Trim();
        if (command.Message is not null) post.Message = command.Message.Trim();

        // Moderación
        if (_profanity is not null)
        {
            if (_profanity.HasProfanity(post.Subject) ||
                _profanity.HasProfanity(post.Topic) ||
                _profanity.HasProfanity(post.Teacher))
                return Result.Fail("El contenido contiene lenguaje inapropiado.", "PROFANITY");
        }

        post.UpdatedAt = _time.UtcNow;
        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
