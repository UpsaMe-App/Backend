namespace UpsaMe.UpsaMe.Api.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        var sw = ValueStopwatch.StartNew();
        var traceId = context.TraceIdentifier;
        var method = context.Request.Method;
        var path = context.Request.Path.Value ?? "/";
        var user = context.User?.Identity?.IsAuthenticated == true ? (context.User.Identity?.Name ?? "auth") : "anon";

        try
        {
            await _next(context);

            _logger.LogInformation("HTTP {Method} {Path} => {Status} in {Elapsed}ms (user: {User}, traceId: {TraceId})",
                method, path, context.Response?.StatusCode, sw.GetElapsedMilliseconds(), user, traceId);
        }
        catch
        {
            // Dejar que ErrorHandlingMiddleware capture, igual logueamos el tiempo
            _logger.LogError("HTTP {Method} {Path} => EXCEPTION in {Elapsed}ms (user: {User}, traceId: {TraceId})",
                method, path, sw.GetElapsedMilliseconds(), user, traceId);
            throw;
        }
    }

    // struct liviano para medir tiempo sin asignaciones
    private readonly struct ValueStopwatch
    {
        private static readonly double _timestampToMs = 1000.0 / TimeSpan.TicksPerSecond;
        private readonly long _start;

        private ValueStopwatch(long start) => _start = start;
        public static ValueStopwatch StartNew() => new(DateTime.UtcNow.Ticks);
        public long GetElapsedMilliseconds() => (long)((DateTime.UtcNow.Ticks - _start) * _timestampToMs);
    }
}