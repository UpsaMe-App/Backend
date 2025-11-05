namespace UpsaMe.UpsaMe.Application.Abstractions
{
    /// <summary>
    /// Servicio para generar y validar tokens JWT de la aplicación.
    /// Solo se declara la abstracción aquí; la implementación va en Infrastructure.
    /// </summary>
    public interface IJwtTokenService
    {
        /// <summary>
        /// Genera un JWT de acceso firmado para el usuario indicado.
        /// </summary>
        /// <param name="userId">Id del usuario (normalmente Guid en string).</param>
        /// <param name="fullName">Nombre completo del usuario (se puede usar en los claims).</param>
        /// <param name="roles">Roles que tendrá el usuario dentro del token (User, Admin, etc.).</param>
        /// <returns>Token JWT de acceso.</returns>
        string GenerateAccessToken(string userId, string fullName, params string[] roles);

        /// <summary>
        /// Genera un refresh token seguro (cadena aleatoria larga) para mantener la sesión.
        /// </summary>
        /// <returns>Refresh token.</returns>
        string GenerateRefreshToken();

        /// <summary>
        /// Valida un refresh token y, si es válido, devuelve el userId asociado.
        /// Si es inválido o expirado, devuelve null.
        /// </summary>
        /// <param name="refreshToken">Refresh token recibido del cliente.</param>
        /// <returns>Id del usuario o null si el token no es válido.</returns>
        string? GetUserIdFromRefreshToken(string refreshToken);
    }
}