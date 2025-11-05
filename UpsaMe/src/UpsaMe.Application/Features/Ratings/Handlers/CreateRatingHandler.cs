using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Abstractions;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Ratings.Commands;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Ratings.Handlers;

public sealed class CreateRatingHandler
{
    private readonly UpsaMeDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _time;

    public CreateRatingHandler(UpsaMeDbContext db, ICurrentUserService currentUser, IDateTimeProvider time)
    {
        _db = db;
        _currentUser = currentUser;
        _time = time;
    }

    public async Task<Result<Guid>> HandleAsync(CreateRatingCommand command, CancellationToken ct = default)
    {
        if (_currentUser.UserId is null)
            return Result<Guid>.Fail("No autenticado.", "UNAUTHORIZED");

        var authorId = _currentUser.UserId.Value;

        if (command.TargetUserId == authorId)
            return Result<Guid>.Fail("No puedes calificarte a ti mismo.", "FORBIDDEN");

        if (command.Stars < 1 || command.Stars > 5)
            return Result<Guid>.Fail("Las estrellas deben estar entre 1 y 5.", "VALIDATION");

        // Verificar que el usuario destino exista
        var targetExists = await _db.Users.AnyAsync(u => u.Id == command.TargetUserId, ct);
        if (!targetExists)
            return Result<Guid>.Fail("Usuario destino no encontrado.", "NOT_FOUND");

        var rating = new Rating
        {
            Id = Guid.NewGuid(),
            AuthorId = authorId,
            TargetUserId = command.TargetUserId,
            Stars = command.Stars,
            Comment = command.Comment?.Trim(),
            PostId = command.PostId,
            CreatedAt = _time.UtcNow
        };

        _db.Ratings.Add(rating);
        await _db.SaveChangesAsync(ct);

        // Recalcular promedio del usuario destino (opcional simple)
        var avg = await _db.Ratings
            .Where(r => r.TargetUserId == command.TargetUserId)
            .AverageAsync(r => (double)r.Stars, ct);

        var target = await _db.Users.FirstAsync(u => u.Id == command.TargetUserId, ct);
        target.AverageRating = (decimal)avg;
        await _db.SaveChangesAsync(ct);

        return Result<Guid>.Ok(rating.Id);
    }
}
