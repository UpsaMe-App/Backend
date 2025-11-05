using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using UpsaMe.UpsaMe.Domain.Exceptions;

namespace UpsaMe.UpsaMe.Api.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DomainException dex)
        {
            _logger.LogWarning(dex, "Domain error: {Message}", dex.Message);
            await WriteProblem(context, StatusCodes.Status422UnprocessableEntity, "Domain validation error", dex.Message, code: dex.Code);
        }
        catch (RateLimitExceededException rlex)
        {
            _logger.LogWarning("Rate limit exceeded for {Key}", rlex.Key);
            await WriteProblem(context, StatusCodes.Status429TooManyRequests, "Too Many Requests", "Se excedió el límite de peticiones. Intenta nuevamente en unos instantes.");
        }
        catch (UnauthorizedAccessException uax)
        {
            _logger.LogWarning(uax, "Unauthorized access");
            await WriteProblem(context, StatusCodes.Status401Unauthorized, "Unauthorized", "No estás autorizado para esta operación.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await WriteProblem(context, StatusCodes.Status500InternalServerError, "Unexpected error", "Ha ocurrido un error inesperado.");
        }
    }

    private static async Task WriteProblem(HttpContext ctx, int status, string title, string detail, string? code = null)
    {
        if (!ctx.Response.HasStarted)
        {
            ctx.Response.ContentType = "application/problem+json";
            ctx.Response.StatusCode = status;

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail,
                Instance = ctx.Request.Path
            };
            problem.Extensions["traceId"] = ctx.TraceIdentifier;
            if (!string.IsNullOrWhiteSpace(code))
                problem.Extensions["code"] = code;

            var json = JsonSerializer.Serialize(problem);
            await ctx.Response.WriteAsync(json);
        }
    }
}

/// <summary>Excepción usada por el RateLimitMiddleware para señalar 429.</summary>
public sealed class RateLimitExceededException : Exception
{
    public string Key { get; }
    public RateLimitExceededException(string key) : base("Rate limit exceeded") => Key = key;
}
