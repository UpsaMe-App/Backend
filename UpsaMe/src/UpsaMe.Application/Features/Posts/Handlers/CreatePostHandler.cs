using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Posts.Commands;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Domain.Enums;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Posts.Handlers;

public sealed class CreatePostHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _time;
    private readonly IProfanityService? _profanity;

    public CreatePostHandler(
        UpsaMeDbContext db,
        ICurrentUserService currentUser,
        IDateTimeProvider time,
        IProfanityService? profanity = null)
    {
        _db = db;
        _currentUser = currentUser;
        _time = time;
        _profanity = profanity;
    }

    public async Task<Result<Guid>> HandleAsync(CreatePostCommand command, CancellationToken ct = default)
    {
        if (_currentUser.UserId is null)
            return Result<Guid>.Fail("No autenticado.", "UNAUTHORIZED");

        // Capa Application hace un doble-check rápido (además del validator en API).
        if (_profanity is not null)
        {
            if (_profanity.HasProfanity(command.Subject) ||
                _profanity.HasProfanity(command.Topic) ||
                _profanity.HasProfanity(command.Teacher))
                return Result<Guid>.Fail("El contenido contiene lenguaje inapropiado.", "PROFANITY");
        }

        var post = new Post
        {
            Id = Guid.NewGuid(),
            AuthorId = _currentUser.UserId.Value,
            CareerId = command.CareerId,
            Subject = command.Subject.Trim(),
            Topic = command.Topic.Trim(),
            Teacher = command.Teacher.Trim(),
            Message = command.Message?.Trim(),
            State = PostState.Open,
            CreatedAt = _time.UtcNow
        };

        _db.Posts.Add(post);
        await _db.SaveChangesAsync(ct);

        return Result<Guid>.Ok(post.Id);
    }
}
