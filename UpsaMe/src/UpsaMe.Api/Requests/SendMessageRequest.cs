using System.ComponentModel.DataAnnotations;

namespace UpsaMe.UpsaMe.Api.Requests;

/// <summary>
/// Envía un mensaje dentro de un hilo de chat.
/// </summary>
public sealed class SendMessageRequest
{
    [Required, StringLength(2000, MinimumLength = 1)]
    public string Body { get; init; } = default!;
}