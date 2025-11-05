using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UpsaMeDbContext _db;
    public UsersController(UpsaMeDbContext db) => _db = db;

    private Guid? CurrentUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                  User.FindFirstValue("sub");
        return Guid.TryParse(sub, out var id) ? id : null;
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetMe(CancellationToken ct)
    {
        var id = CurrentUserId();
        if (id is null) return Unauthorized();

        var user = await _db.Users
            .Include(u => u.Career)
            .Include(u => u.Skills)
            .FirstOrDefaultAsync(u => u.Id == id, ct);

        if (user is null) return NotFound();

        return Ok(new
        {
            user.Id,
            user.FullName,
            Email = user.InstitutionalEmail.Value,
            Career = user.Career?.Name,
            user.Semester,
            user.Phone,
            user.PhotoUrl,
            user.AverageRating,
            Skills = user.Skills.Select(s => new { s.SubjectName, s.Average })
        });
    }

    public sealed record UpdateProfileRequest(string FullName, string Semester, string? Phone, string? PhotoUrl, Guid? CareerId);

    [Authorize]
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateProfileRequest req, CancellationToken ct)
    {
        var id = CurrentUserId();
        if (id is null) return Unauthorized();

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);
        if (user is null) return NotFound();

        user.FullName = req.FullName;
        user.Semester = req.Semester;
        user.Phone = req.Phone;
        user.PhotoUrl = req.PhotoUrl;
        user.CareerId = req.CareerId;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    public sealed record UpsertSkill(string SubjectName, decimal Average);

    [Authorize]
    [HttpPut("me/skills")]
    public async Task<IActionResult> UpsertSkills([FromBody] List<UpsertSkill> skills, CancellationToken ct)
    {
        var id = CurrentUserId();
        if (id is null) return Unauthorized();

        var user = await _db.Users
            .Include(u => u.Skills)
            .FirstOrDefaultAsync(u => u.Id == id, ct);
        if (user is null) return NotFound();

        // Upsert simple
        foreach (var s in skills)
        {
            var existing = user.Skills.FirstOrDefault(x => x.SubjectName == s.SubjectName);
            if (existing is null)
            {
                user.Skills.Add(new Domain.Entities.Skill
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    SubjectName = s.SubjectName,
                    Average = s.Average
                });
            }
            else
            {
                existing.Average = s.Average;
            }
        }
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
