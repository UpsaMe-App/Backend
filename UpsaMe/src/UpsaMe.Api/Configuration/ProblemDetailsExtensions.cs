using UpsaMe.UpsaMe.Domain.Exceptions;

namespace UpsaMe.UpsaMe.Api.Configuration;

public static class ProblemDetailsExtensions
{
    /// <summary>
    /// Configura ProblemDetails para formatear errores de manera uniforme.
    /// Mapea DomainException a 422 UnprocessableEntity.
    /// </summary>
    public static IServiceCollection AddProblemDetailsWithDomainMapping(this IServiceCollection services)
    {
        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = ctx =>
            {
                var traceId = ctx.HttpContext.TraceIdentifier;
                ctx.ProblemDetails.Extensions["traceId"] = traceId;

                // Si viene de DomainException, devuelve 422:
                if (ctx.Exception is DomainException de)
                {
                    ctx.ProblemDetails.Title = "Error de dominio";
                    ctx.ProblemDetails.Status = StatusCodes.Status422UnprocessableEntity;
                    if (!string.IsNullOrWhiteSpace(de.Code))
                        ctx.ProblemDetails.Extensions["code"] = de.Code;
                }
                // Otros errores quedan al mapeo por defecto (400/500 según throw).
            };
        });

        return services;
    }
}