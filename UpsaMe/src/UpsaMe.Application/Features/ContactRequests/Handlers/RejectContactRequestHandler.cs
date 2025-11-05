using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.ContactRequests.Commands;
using UpsaMe.UpsaMe.Domain.Enums;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.ContactRequests.Handlers;

public sealed class RejectContactRequestHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _time;

    public RejectContactRequestHandler(
        UpsaMeDbContext db,
        ICurrentUserService currentUser,
        IDateTimeProvider time)
    {
        _db = db;
        _currentUser = currentUser;
        _time = time;
    }

    public async Task<Result> HandleAsync(RejectContactRequestCommand command, CancellationToken ct = default)
    {
        if (_currentUser.UserId is null)
            return Result.Fail("No autenticado.", "UNAUTHORIZED");

        var cr = await _db.ContactRequests
            .Include(x => x.Post)
            .FirstOrDefaultAsync(x => x.Id == command.ContactRequestId, ct);

        if (cr is null)
            return Result.Fail("Solicitud no encontrada.", "NOT_FOUND");

        // Solo el autor del post puede rechazar
        if (cr.Post.AuthorId != _currentUser.UserId.Value)
            return Result.Fail("No estás autorizado para rechazar esta solicitud.", "FORBIDDEN");

        if (cr.State != ContactRequestState.Pending)
            return Result.Fail("La solicitud ya fue procesada.", "INVALID_STATE");

        cr.State = ContactRequestState.Rejected;
        cr.RejectedAt = _time.UtcNow;
        cr.RejectReason = command.Reason;

        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}