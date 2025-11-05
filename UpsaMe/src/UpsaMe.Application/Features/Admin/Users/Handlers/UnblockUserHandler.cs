using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Admin.Users.Commands;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Admin.Users.Handlers;

/// <summary>
/// Maneja el desbloqueo de usuarios.
/// </summary>
public sealed class UnblockUserHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly IDateTimeProvider _time;

    public UnblockUserHandler(UpsaMeDbContext db, IDateTimeProvider time)
    {
        _db = db;
        _time = time;
    }

    public async Task<Result> HandleAsync(UnblockUserCommand command, CancellationToken ct = default)
    {
        var user = await _db.Users.FindAsync(new object[] { command.TargetUserId }, ct);
        if (user is null)
            return Result.Fail("Usuario no encontrado.", "NOT_FOUND");

        // Buscar bloqueo activo del usuario objetivo
        var activeBlock = await _db.Blocks
            .Where(b => b.BlockedUserId == command.TargetUserId && b.IsActive)
            .FirstOrDefaultAsync(ct);

        if (activeBlock is null)
            return Result.Fail("El usuario no está actualmente bloqueado.", "NOT_BLOCKED");

        // Marcar el bloqueo como inactivo
        activeBlock.IsActive = false;
        activeBlock.UnblockedAt = _time.UtcNow;
        activeBlock.UnblockedBy = command.AdminId;           // quién lo desbloquea
        if (!string.IsNullOrWhiteSpace(command.Notes))
            activeBlock.Notes = command.Notes;

        // Estado del usuario
        user.IsBlocked = false;
        user.BlockedUntil = null;

        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}