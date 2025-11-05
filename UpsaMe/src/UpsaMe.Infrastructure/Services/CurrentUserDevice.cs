//Es una prueba, no se sabe si va ser utilizada realmente
//Es esencial en el momento que empiece a correr el programa
//Ver como implementarlo 
using System.Security.Claims;
using UpsaMe.UpsaMe.Application.Abstractions;

namespace UpsaMe.UpsaMe.Infrastructure.Services;

public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _http;

    public CurrentUserService(IHttpContextAccessor http) => _http = http;

    private ClaimsPrincipal? User => _http.HttpContext?.User;

    public Guid? UserId
        => Guid.TryParse(User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? User?.FindFirstValue("sub"), out var id)
            ? id : null;

    public string? Email => User?.FindFirstValue(ClaimTypes.Email);
    public string? Name  => User?.Identity?.Name;
    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public IReadOnlyCollection<string> Roles
        => User?.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToArray()
           ?? Array.Empty<string>();

    public bool IsInRole(string role) => Roles.Contains(role, StringComparer.OrdinalIgnoreCase);
}