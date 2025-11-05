namespace UpsaMe.UpsaMe.Application.Features.Ratings.Commands;

/// <summary>
/// Crea una calificación (1..5) hacia un usuario. El autor se toma del contexto.
/// </summary>
public sealed record CreateRatingCommand(
    Guid TargetUserId,
    int Stars,                 // 1..5
    string? Comment = null,    // opcional
    Guid? PostId = null        // opcional: post asociado al trato
);