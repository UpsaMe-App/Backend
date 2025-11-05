using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UpsaMe.UpsaMe.Api.Auth.GoogleOAuth;
using UpsaMe.UpsaMe.Application.Features.Auth.Handlers;

namespace UpsaMe.UpsaMe.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IGoogleAuthHandler _google;

    public AuthController(IGoogleAuthHandler google)
    {
        _google = google;
    }

    // ===============================
    // 1️⃣ LOGIN CON GOOGLE
    // ===============================

    public sealed record GoogleLoginRequest(string IdToken);
    public sealed record GoogleLoginResponse(
        bool Success,
        string? Token,
        string? Email,
        string? FullName,
        string? Error
    );

    /// <summary>
    /// Inicia sesión con Google OAuth y devuelve el token JWT si el dominio es institucional.
    /// </summary>
    [HttpPost("google")]
    [AllowAnonymous]
    public async Task<ActionResult<GoogleLoginResponse>> Google([FromBody] GoogleLoginRequest req, CancellationToken ct)
    {
        var result = await _google.AuthenticateAsync(req.IdToken, ct);

        if (!result.Success)
            return Unauthorized(new GoogleLoginResponse(false, null, null, null, result.Error));

        return Ok(new GoogleLoginResponse(true, result.JwtToken, result.Email, result.FullName, null));
    }

    // ===============================
    // 2️⃣ INFO DEL USUARIO ACTUAL
    // ===============================

    /// <summary>
    /// Devuelve la información del usuario autenticado (según el token JWT).
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetAuthInfo(
        [FromServices] GetAuthInfoHandler handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(ct);

        if (!result.Success)
        {
            return Problem(
                title: "Error al obtener información del usuario",
                detail: result.Error,   // usamos Error en lugar de Message
                statusCode: 400);
        }

        return Ok(result.Value);
    }
}