using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.ContactRequests.Handlers;

public sealed class GetContactRequestByIdHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public GetContactRequestByIdHandler(UpsaMeDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<Result<ContactRequest>> HandleAsync(Guid contactRequestId, CancellationToken ct = default)
    {
        if (_currentUser.UserId is null)
            return Result<ContactRequest>.Fail("No autenticado.", "UNAUTHORIZED");

        var me = _currentUser.UserId.Value;

        var cr = await _db.ContactRequests
            .Include(x => x.Post)
            .FirstOrDefaultAsync(x => x.Id == contactRequestId, ct);

        if (cr is null)
            return Result<ContactRequest>.Fail("Solicitud no encontrada.", "NOT_FOUND");

        // Solo puede ver el autor del post o el helper que la envió
        if (cr.Post.AuthorId != me && cr.HelperId != me)
            return Result<ContactRequest>.Fail("No estás autorizado para ver esta solicitud.", "FORBIDDEN");

        return Result<ContactRequest>.Ok(cr);
    }
}