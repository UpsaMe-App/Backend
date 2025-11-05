using Microsoft.Extensions.Diagnostics.HealthChecks;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Api.Configuration;

public static class HealthChecksExtensions
{
    /// <summary>
    /// Registra health checks mínimos.
    /// - self: siempre Healthy si el proceso está vivo.
    /// - sql: si UpsaMeDbContext está registrado (EF Core).
    /// </summary>
    public static IServiceCollection AddAppHealthChecks(this IServiceCollection services, IConfiguration _)
    {
        var hc = services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy());

        // Agrega el check de DB si está disponible el DbContext:
        // (no revienta si no existe; esto lo compila porque referenciamos el tipo)
        hc.AddDbContextCheck<UpsaMeDbContext>(name: "sql", failureStatus: HealthStatus.Unhealthy);

        return services;
    }
}