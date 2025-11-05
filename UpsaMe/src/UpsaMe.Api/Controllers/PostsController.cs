using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Domain.Enums;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly UpsaMeDbContext _db;
    public PostsController(UpsaMeDbContext db) => _db = db;

    private Guid? CurrentUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(sub, out var id) ? id : null;
    }

    public sealed record CreatePostRequest(string Subject, string Topic, string Teacher);

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePostRequest req, CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null) return Unauthorized();

        var user = await _db.Users.Include(u=>u.Career).FirstOrDefaultAsync(u => u.Id == me, ct);
        if (user is null) return NotFound("User not found.");

        var post = new Post
        {
            Id = Guid.NewGuid(),
            AuthorId = user.Id,
            CareerId = user.CareerId,
            SemesterSnapshot = user.Semester,
            Subject = req.Subject,
            Topic = req.Topic,
            Teacher = req.Teacher,
            State = PostState.Published,
            CreatedAt = DateTime.UtcNow
        };

        _db.Posts.Add(post);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = post.Id }, new { post.Id });
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? careerSlug, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var query = _db.Posts
            .AsNoTracking()
            .Where(p => p.State == PostState.Published)
            .OrderByDescending(p => p.CreatedAt)
            .Include(p => p.Author)
            .ThenInclude(a => a.Career)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(careerSlug))
            query = query.Where(p => p.Career != null && p.Career.Slug == careerSlug);

        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).Select(p => new
        {
            p.Id,
            Author = p.Author.FullName,
            Career = p.Career != null ? p.Career.Name : null,
            p.SemesterSnapshot,
            p.Subject,
            p.Topic,
            p.Teacher,
            p.CreatedAt
        }).ToListAsync(ct);

        return Ok(new { total, page, pageSize, items });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var p = await _db.Posts
            .Include(x => x.Author)
            .Include(x => x.Career)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p is null) return NotFound();
        return Ok(p);
    }

    public sealed record UpdatePostRequest(string Subject, string Topic, string Teacher);

    [Authorize]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePostRequest req, CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null) return Unauthorized();

        var p = await _db.Posts.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p is null) return NotFound();
        if (p.AuthorId != me) return Forbid();

        p.Subject = req.Subject;
        p.Topic = req.Topic;
        p.Teacher = req.Teacher;
        p.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> SoftDelete(Guid id, CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null) return Unauthorized();

        var p = await _db.Posts.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p is null) return NotFound();
        if (p.AuthorId != me) return Forbid();

        p.State = PostState.Deleted;
        p.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [Authorize]
    [HttpPost("{id:guid}/close-deal")]
    public async Task<IActionResult> CloseDeal(Guid id, CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null) return Unauthorized();

        var p = await _db.Posts.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p is null) return NotFound();

        // Solo el autor puede cerrar
        if (p.AuthorId != me) return Forbid();

        p.State = PostState.Closed;
        p.ClosedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
