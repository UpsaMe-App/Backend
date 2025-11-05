using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Admin.Users.Commands;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Admin.Users.Handlers;

/// <summary>
/// Maneja el bloqueo de usuarios por parte de administradores o moderadores.
/// </summary>
public sealed class BlockUserHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly IDateTimeProvider _time;

    public BlockUserHandler(UpsaMeDbContext db, IDateTimeProvider time)
    {
        _db = db;
        _time = time;
    }

    public async Task<Result> HandleAsync(BlockUserCommand command, CancellationToken ct = default)
    {
        var user = await _db.Users.FindAsync(new object[] { command.TargetUserId }, ct);
        if (user is null)
            return Result.Fail("Usuario no encontrado.", "NOT_FOUND");

        // Verificar si ya hay un bloqueo activo
        var existingBlock = await _db.Blocks
            .Where(b => b.BlockedUserId == command.TargetUserId && b.IsActive)
            .FirstOrDefaultAsync(ct);

        if (existingBlock is not null)
            return Result.Fail("El usuario ya está bloqueado.", "ALREADY_BLOCKED");

        // Crear nuevo bloqueo
        var block = new Block
        {
            Id = Guid.NewGuid(),
            BlockedUserId = command.TargetUserId,  // antes: UserId
            BlockerId = command.AdminId,           // antes: AdminId
            Reason = command.Reason,
            Notes = command.Notes,
            CreatedAt = _time.UtcNow,
            BlockUntilUtc = command.BlockUntilUtc,
            IsActive = true
        };

        user.IsBlocked = true;
        user.BlockedUntil = command.BlockUntilUtc;

        _db.Blocks.Add(block);
        await _db.SaveChangesAsync(ct);

        return Result.Ok();
    }
}