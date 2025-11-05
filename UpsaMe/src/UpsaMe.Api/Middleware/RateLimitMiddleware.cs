using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace UpsaMe.UpsaMe.Api.Middleware;

/// <summary>Opciones de rate limit (ventana deslizante por IP).</summary>
public sealed class RateLimitOptions
{
    public int WindowSeconds { get; set; } = 60;   // ventana de 60s
    public int MaxRequests { get; set; } = 120;    // máximo 120 requests por ventana
    public string HeaderLimit { get; set; } = "X-RateLimit-Limit";
    public string HeaderRemaining { get; set; } = "X-RateLimit-Remaining";
    public string HeaderReset { get; set; } = "X-RateLimit-Reset";
}

internal sealed class HitCounter
{
    // timestamps (UTC) de cada request
    public LinkedList<DateTime> Hits { get; } = new();
}

public class RateLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitMiddleware> _logger;
    private readonly IMemoryCache _cache;
    private readonly RateLimitOptions _options;

    public RateLimitMiddleware(
        RequestDelegate next,
        ILogger<RateLimitMiddleware> logger,
        IMemoryCache cache,
        IOptions<RateLimitOptions> options)
    {
        _next = next;
        _logger = logger;
        _cache = cache;
        _options = options.Value;
    }

    public async Task Invoke(HttpContext context)
    {
        var key = GetClientKey(context);
        var now = DateTime.UtcNow;
        var windowStart = now.AddSeconds(-_options.WindowSeconds);

        var counter = _cache.GetOrCreate($"rl:{key}", entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromSeconds(_options.WindowSeconds * 2);
            return new HitCounter();
        })!;

        lock (counter)
        {
            // Purga hits fuera de la ventana
            while (counter.Hits.First is { } first && first.Value < windowStart)
                counter.Hits.RemoveFirst();

            counter.Hits.AddLast(now);

            var remaining = Math.Max(0, _options.MaxRequests - counter.Hits.Count);
            var resetIn = _options.WindowSeconds - (int)(now - counter.Hits.First!.Value).TotalSeconds;

            context.Response.Headers[_options.HeaderLimit] = _options.MaxRequests.ToString();
            context.Response.Headers[_options.HeaderRemaining] = remaining.ToString();
            context.Response.Headers[_options.HeaderReset] = Math.Max(0, resetIn).ToString();

            if (counter.Hits.Count > _options.MaxRequests)
            {
                _logger.LogInformation("Rate limit hit by {Key}. Count={Count}", key, counter.Hits.Count);
                throw new RateLimitExceededException(key);
            }
        }

        await _next(context);
    }

    private static string GetClientKey(HttpContext ctx)
    {
        // Puedes mejorar con X-Forwarded-For detrás de proxy/CDN
        var ip = ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var path = ctx.Request.Path.Value ?? "/";
        // si quieres por ruta e IP: $"{ip}:{path}"
        return ip;
    }
}
