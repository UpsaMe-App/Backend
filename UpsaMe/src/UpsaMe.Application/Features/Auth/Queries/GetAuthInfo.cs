namespace UpsaMe.UpsaMe.Application.Features.Auth.Queries;

/// <summary>
/// Consulta para obtener la información del usuario autenticado.
/// </summary>
public sealed class GetAuthInfoQuery
{
    /// <summary>
    /// Si se especifica, busca otro usuario por Id (solo admin).  
    /// Si se deja nulo, usa el usuario actual del token JWT.
    /// </summary>
    public Guid? UserId { get; init; }

    /// <summary>
    /// Incluye datos relacionados opcionalmente (carrera, estadísticas, etc.)
    /// </summary>
    public bool IncludeDetails { get; init; } = true;
}