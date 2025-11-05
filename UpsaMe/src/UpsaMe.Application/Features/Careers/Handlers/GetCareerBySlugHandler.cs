using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Application.Features.Careers.Queries;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Careers.Handlers;

/// <summary>
/// Devuelve una carrera por su slug. 
/// </summary>
public sealed class GetCareerBySlugHandler
{
    private readonly UpsaMeDbContext _db;

    public GetCareerBySlugHandler(UpsaMeDbContext db) => _db = db;

    public async Task<Result<Career>> HandleAsync(GetCareerBySlugQuery query, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(query.Slug))
            return Result<Career>.Fail("Slug requerido.", "BAD_REQUEST");

        var career = await _db.Careers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Slug == query.Slug, ct);

        return career is null
            ? Result<Career>.Fail("Carrera no encontrada.", "NOT_FOUND")
            : Result<Career>.Ok(career);
    }
}