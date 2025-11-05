using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.ContactRequests.Handlers;

public sealed class ListForMeHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public ListForMeHandler(UpsaMeDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    /// <summary>
    /// Devuelve las solicitudes que me involucran (como autor del post o como helper).
    /// </summary>
    public async Task<Result<List<ContactRequest>>> HandleAsync(CancellationToken ct = default)
    {
        if (_currentUser.UserId is null)
            return Result<List<ContactRequest>>.Fail("No autenticado.", "UNAUTHORIZED");

        var me = _currentUser.UserId.Value;

        var list = await _db.ContactRequests
            .Include(x => x.Post)
            .Where(x => x.HelperId == me || x.Post.AuthorId == me)
            .OrderByDescending(x => x.CreatedAt)
            .Take(200) // límite razonable para no traer todo
            .ToListAsync(ct);

        return Result<List<ContactRequest>>.Ok(list);
    }
}