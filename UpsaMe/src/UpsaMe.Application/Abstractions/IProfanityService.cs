namespace UpsaMe.UpsaMe.Application.Abstractions;

/// <summary>
/// Servicio de moderación de texto (profanidad / términos restringidos).
/// Implementación típica: carga listas de Resources y aplica normalización + regex.
/// </summary>
public interface IProfanityService
{
    /// <summary>True si el texto contiene términos bloqueados.</summary>
    bool HasProfanity(string text);

    /// <summary>Analiza el texto y devuelve coincidencias/explicaciones.</summary>
    ProfanityCheckResult CheckText(string text);
}

/// <summary>Resultado detallado de la revisión de profanidad.</summary>
public sealed record ProfanityCheckResult(
    bool HasProfanity,
    IReadOnlyList<string> Matches,           // términos encontrados (normalizados)
    IReadOnlyList<string>? RegexMatches = null // coincidencias por patrones, si aplica
);