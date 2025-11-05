namespace UpsaMe.UpsaMe.Api.Responses;

public class ApiResponse<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public string? Message { get; init; }
    public string? Code { get; init; }
    public string? TraceId { get; init; }
    public Dictionary<string, string[]>? Errors { get; init; }

    // 🔧 CAMBIO: de private → protected
    protected ApiResponse(bool success, T? data, string? message = null, string? code = null, string? traceId = null, Dictionary<string, string[]>? errors = null)
        => (Success, Data, Message, Code, TraceId, Errors) = (success, data, message, code, traceId, errors);

    public static ApiResponse<T> Ok(T data, string? message = null, string? traceId = null)
        => new(true, data, message, traceId: traceId);

    public static ApiResponse<T> Fail(string message, string? code = null, string? traceId = null, Dictionary<string, string[]>? errors = null)
        => new(false, default, message, code, traceId, errors);
}

// Versión no genérica
public sealed class ApiResponse : ApiResponse<object?>
{
    private ApiResponse(bool success, object? data, string? message = null, string? code = null, string? traceId = null, Dictionary<string, string[]>? errors = null)
        : base(success, data, message, code, traceId, errors) { }

    public static ApiResponse Ok(string? message = null, string? traceId = null)
        => new(true, null, message, traceId: traceId);

    public static ApiResponse Fail(string message, string? code = null, string? traceId = null, Dictionary<string, string[]>? errors = null)
        => new(false, null, message, code, traceId, errors);
}