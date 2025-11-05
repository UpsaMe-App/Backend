using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ThreadsController : ControllerBase
{
    private readonly UpsaMeDbContext _db;
    public ThreadsController(UpsaMeDbContext db) => _db = db;

    private Guid? CurrentUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(sub, out var id) ? id : null;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null) return Unauthorized();

        var threads = await _db.ChatThreads
            .AsNoTracking()
            .Where(t => t.UserAId == me || t.UserBId == me)
            .OrderByDescending(t => t.OpenedAt)
            .Select(t => new { t.Id, t.PostId, t.IsClosed, t.OpenedAt, t.ClosedAt })
            .ToListAsync(ct);

        return Ok(threads);
    }

    [Authorize]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null) return Unauthorized();

        var t = await _db.ChatThreads
            .Include(x => x.Messages)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (t is null) return NotFound();
        if (t.UserAId != me && t.UserBId != me) return Forbid();

        return Ok(new
        {
            t.Id,
            t.PostId,
            t.IsClosed,
            Messages = t.Messages.OrderBy(m => m.SentAt).Select(m => new
            {
                m.Id, m.SenderId, m.Body, m.SentAt, m.SeenAt
            })
        });
    }

    public sealed record SendMessageRequest(string Body);

    [Authorize]
    [HttpPost("{id:guid}/messages")]
    public async Task<IActionResult> Send(Guid id, [FromBody] SendMessageRequest req, CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null) return Unauthorized();

        var t = await _db.ChatThreads.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (t is null) return NotFound();
        if (t.UserAId != me && t.UserBId != me) return Forbid();
        if (t.IsClosed) return BadRequest("Thread cerrado.");

        var msg = new ChatMessage
        {
            Id = Guid.NewGuid(),
            ThreadId = t.Id,
            SenderId = me.Value,
            Body = req.Body,
            SentAt = DateTime.UtcNow
        };

        _db.ChatMessages.Add(msg);
        await _db.SaveChangesAsync(ct);
        return Ok(new { msg.Id, msg.SentAt });
    }
}
