using System.ComponentModel.DataAnnotations;

namespace UpsaMe.UpsaMe.Api.Requests;

/// <summary>
/// Crea una calificación entre pares.
/// </summary>
public sealed class CreateRatingRequest
{
    [Required]
    public Guid TargetUserId { get; init; }

    /// <summary>Opcional: post asociado al trato que originó la clase.</summary>
    public Guid? PostId { get; init; }

    [Range(1, 5)]
    public int Stars { get; init; }

    [StringLength(500)]
    public string? Comment { get; init; }
}