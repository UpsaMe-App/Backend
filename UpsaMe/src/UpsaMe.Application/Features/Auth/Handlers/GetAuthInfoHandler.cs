using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Infrastructure.Persistence;
using UpsaMe.UpsaMe.Domain.Entities;            // 👈 Aquí está User

namespace UpsaMe.UpsaMe.Application.Features.Auth.Handlers;

/// <summary>
/// Devuelve la información del usuario actual autenticado (según el token JWT).
/// </summary>
public sealed class GetAuthInfoHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public GetAuthInfoHandler(UpsaMeDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<Result<User>> HandleAsync(CancellationToken ct = default)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
            return Result<User>.Fail("No se pudo identificar al usuario actual.", "UNAUTHORIZED");

        var user = await _db.Users
            .Include(u => u.Career)
            .Include(u => u.Stats)
            .FirstOrDefaultAsync(u => u.Id == userId.Value, ct);

        return user is null
            ? Result<User>.Fail("Usuario no encontrado.", "NOT_FOUND")
            : Result<User>.Ok(user);
    }
}