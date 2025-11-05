using System.ComponentModel.DataAnnotations;

namespace UpsaMe.UpsaMe.Api.Requests;

/// <summary>
/// Actualiza un Post (notita) existente.
/// </summary>
public sealed class UpdatePostRequest
{
    [Required, StringLength(120, MinimumLength = 2)]
    public string Subject { get; init; } = default!;

    [Required, StringLength(240, MinimumLength = 2)]
    public string Topic { get; init; } = default!;

    [Required, StringLength(120, MinimumLength = 2)]
    public string Teacher { get; init; } = default!;
}