using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Application.Common.Results;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Application.Features.Posts.Handlers;

public sealed class GetPostByIdHandler
{
    private readonly UpsaMeDbContext _db;

    public GetPostByIdHandler(UpsaMeDbContext db) => _db = db;

    public async Task<Result<Post>> HandleAsync(Guid postId, CancellationToken ct = default)
    {
        var post = await _db.Posts
            .Include(p => p.Career)
            .Include(p => p.Author)
            .FirstOrDefaultAsync(p => p.Id == postId, ct);

        return post is null
            ? Result<Post>.Fail("Post no encontrado.", "NOT_FOUND")
            : Result<Post>.Ok(post);
    }
}