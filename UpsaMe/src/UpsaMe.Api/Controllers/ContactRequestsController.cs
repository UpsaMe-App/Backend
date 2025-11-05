using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Domain.Enums;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Api.Controllers;

[ApiController]
[Route("api")]
public class ContactRequestsController : ControllerBase
{
    private readonly UpsaMeDbContext _db;
    public ContactRequestsController(UpsaMeDbContext db) => _db = db;

    private Guid? CurrentUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(sub, out var id) ? id : null;
    }

    [Authorize]
    [HttpPost("posts/{postId:guid}/contact-requests")]
    public async Task<IActionResult> Create(Guid postId, CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null) return Unauthorized();

        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == postId, ct);
        if (post is null) return NotFound();

        // Evitar duplicado por índice único (PostId, HelperId)
        var cr = new ContactRequest
        {
            Id = Guid.NewGuid(),
            PostId = postId,
            HelperId = me.Value,
            State = ContactRequestState.Pending
        };

        _db.ContactRequests.Add(cr);
        await _db.SaveChangesAsync(ct);
        return Ok(new { cr.Id, cr.State });
    }

    [Authorize]
    [HttpPost("contact-requests/{id:guid}/accept")]
    public async Task<IActionResult> Accept(Guid id, CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null) return Unauthorized();

        var cr = await _db.ContactRequests
            .Include(x => x.Post)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (cr is null) return NotFound();

        // Solo el autor del post puede aceptar
        if (cr.Post.AuthorId != me) return Forbid();

        cr.State = ContactRequestState.Accepted;
        cr.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [Authorize]
    [HttpPost("contact-requests/{id:guid}/reject")]
    public async Task<IActionResult> Reject(Guid id, CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null) return Unauthorized();

        var cr = await _db.ContactRequests
            .Include(x => x.Post)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (cr is null) return NotFound();

        if (cr.Post.AuthorId != me) return Forbid();

        cr.State = ContactRequestState.Rejected;
        cr.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
