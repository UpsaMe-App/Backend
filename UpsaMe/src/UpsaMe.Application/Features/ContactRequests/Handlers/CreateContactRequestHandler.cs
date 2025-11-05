using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.ContactRequests.Commands;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Domain.Enums;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.ContactRequests.Handlers;

public sealed class CreateContactRequestHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _time;

    public CreateContactRequestHandler(
        UpsaMeDbContext db,
        ICurrentUserService currentUser,
        IDateTimeProvider time)
    {
        _db = db;
        _currentUser = currentUser;
        _time = time;
    }

    public async Task<Result<Guid>> HandleAsync(CreateContactRequestCommand command, CancellationToken ct = default)
    {
        if (_currentUser.UserId is null)
            return Result<Guid>.Fail("No autenticado.", "UNAUTHORIZED");

        var me = _currentUser.UserId.Value;

        // 1) Validar post
        var post = await _db.Posts
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == command.PostId, ct);

        if (post is null)
            return Result<Guid>.Fail("Post no encontrado.", "NOT_FOUND");

        // Evitar solicitar contacto con uno mismo
        if (post.AuthorId == me)
            return Result<Guid>.Fail("No puedes solicitar contacto a tu propio post.", "INVALID_OPERATION");

        // 2) Evitar duplicados (índice único ya lo refuerza)
        var exists = await _db.ContactRequests
            .AnyAsync(cr => cr.PostId == command.PostId && cr.HelperId == me && cr.State != ContactRequestState.Rejected, ct);

        if (exists)
            return Result<Guid>.Fail("Ya enviaste una solicitud para este post.", "ALREADY_EXISTS");

        // 3) Crear solicitud
        var cr = new ContactRequest
        {
            Id = Guid.NewGuid(),
            PostId = command.PostId,
            HelperId = me,
            Message = command.Message,
            State = ContactRequestState.Pending,
            CreatedAt = _time.UtcNow
        };

        _db.ContactRequests.Add(cr);
        await _db.SaveChangesAsync(ct);

        return Result<Guid>.Ok(cr.Id);
    }
}
