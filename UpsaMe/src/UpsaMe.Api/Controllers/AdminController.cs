using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Api.Auth.Policies;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = AuthorizationPolicies.AdminsOnly)]
public class AdminController : ControllerBase
{
    private readonly UpsaMeDbContext _db;
    public AdminController(UpsaMeDbContext db) => _db = db;

    [HttpGet("reports")]
    public async Task<IActionResult> ListReports([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var q = _db.Reports.AsNoTracking().OrderByDescending(r => r.CreatedAt);
        var total = await q.CountAsync(ct);
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return Ok(new { total, page, pageSize, items });
    }

    public sealed record BlockUserRequest(Guid UserId, string? Reason);

    [HttpPost("block-user")]
    public async Task<IActionResult> BlockUser([FromBody] BlockUserRequest req, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == req.UserId, ct);
        if (user is null) return NotFound();

        user.IsBlocked = true;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    public sealed record UnblockUserRequest(Guid UserId);

    [HttpPost("unblock-user")]
    public async Task<IActionResult> UnblockUser([FromBody] UnblockUserRequest req, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == req.UserId, ct);
        if (user is null) return NotFound();

        user.IsBlocked = false;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}