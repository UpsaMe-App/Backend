using System.ComponentModel.DataAnnotations;

namespace UpsaMe.UpsaMe.Api.Requests;

/// <summary>
/// Crea un Post (notita) visible en el Home.
/// </summary>
public sealed class CreatePostRequest
{
    [Required, StringLength(120, MinimumLength = 2)]
    public string Subject { get; init; } = default!;

    [Required, StringLength(240, MinimumLength = 2)]
    public string Topic { get; init; } = default!;

    [Required, StringLength(120, MinimumLength = 2)]
    public string Teacher { get; init; } = default!;
}