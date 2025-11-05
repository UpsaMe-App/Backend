using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RatingController : ControllerBase
{
    private readonly UpsaMeDbContext _db;
    public RatingController(UpsaMeDbContext db) => _db = db;

    private Guid? CurrentUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(sub, out var id) ? id : null;
    }

    public sealed record CreateRatingRequest(Guid TargetUserId, Guid? PostId, int Stars, string? Comment);

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRatingRequest req, CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null) return Unauthorized();
        if (req.Stars < 1 || req.Stars > 5) return BadRequest("Stars debe ser 1..5.");

        // (Opcional) Verificar que el Post esté cerrado antes de permitir rating

        var rating = new Rating
        {
            Id = Guid.NewGuid(),
            AuthorId = me.Value, // <- antes: RaterId
            TargetUserId = req.TargetUserId,
            PostId = req.PostId,
            Stars = req.Stars,
            Comment = req.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _db.Ratings.Add(rating);
        await _db.SaveChangesAsync(ct);

        // Recalcular promedio con una consulta (más preciso)
        var avg = await _db.Ratings
            .Where(r => r.TargetUserId == req.TargetUserId)
            .AverageAsync(r => (double)r.Stars, ct);

        var target = await _db.Users.FirstOrDefaultAsync(u => u.Id == req.TargetUserId, ct);
        if (target is not null)
        {
            target.AverageRating = (decimal)Math.Round(avg, 2);
            await _db.SaveChangesAsync(ct);
        }

        return Ok(new { rating.Id });
    }
}
