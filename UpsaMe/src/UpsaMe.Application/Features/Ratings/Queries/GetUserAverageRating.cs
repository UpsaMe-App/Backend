namespace UpsaMe.UpsaMe.Application.Features.Ratings.Queries;

/// <summary>Promedio de calificaciones de un usuario.</summary>
public sealed record GetUserAverageRatingQuery(Guid UserId);