namespace UpsaMe.UpsaMe.Application.Common.Results;

/// <summary>
/// Resultado uniforme para operaciones (éxito, error, validación, etc.)
/// Usado internamente en handlers y devuelto a la capa API.
/// </summary>
public class Result
{
    public bool Success { get; }
    public string? Error { get; }
    public string? Code { get; }

    protected Result(bool success, string? error = null, string? code = null)
    {
        Success = success;
        Error = error;
        Code = code;
    }

    public static Result Ok() => new(true);
    public static Result Fail(string error, string? code = null) => new(false, error, code);
}

public sealed class Result<T> : Result
{
    public T? Value { get; }

    private Result(bool success, T? value, string? error, string? code)
        : base(success, error, code)
    {
        Value = value;
    }

    public static Result<T> Ok(T value) => new(true, value, null, null);
    public static new Result<T> Fail(string error, string? code = null) => new(false, default, error, code);
}