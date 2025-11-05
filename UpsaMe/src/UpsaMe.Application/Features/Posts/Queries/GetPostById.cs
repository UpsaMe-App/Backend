namespace UpsaMe.UpsaMe.Application.Features.Posts.Queries;

/// <summary>Consulta un Post por su Id.</summary>
public sealed record GetPostByIdQuery(Guid PostId);