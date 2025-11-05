namespace UpsaMe.UpsaMe.Application.Features.Careers.Queries;

/// <summary>
/// Consulta para obtener una carrera por su slug (ej: "ingenieria-informatica-administrativa").
/// </summary>
public sealed record GetCareerBySlugQuery(string Slug);