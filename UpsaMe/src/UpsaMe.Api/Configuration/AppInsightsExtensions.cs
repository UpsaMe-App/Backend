using Microsoft.ApplicationInsights.AspNetCore.Extensions;

namespace UpsaMe.UpsaMe.Api.Configuration;

public static class AppInsightsExtensions
{
    /// <summary>
    /// Registra Application Insights si hay ConnectionString configurado.
    /// appsettings: { "ApplicationInsights": { "ConnectionString": "InstrumentationKey=...;IngestionEndpoint=..." } }
    /// </summary>
    public static IServiceCollection AddAppInsights(this IServiceCollection services, IConfiguration config)
    {
        var connStr = config["ApplicationInsights:ConnectionString"];
        if (!string.IsNullOrWhiteSpace(connStr))
        {
            var options = new ApplicationInsightsServiceOptions
            {
                ConnectionString = connStr,
                EnableAdaptiveSampling = true,
                EnablePerformanceCounterCollectionModule = false
            };
            services.AddApplicationInsightsTelemetry(options);
        }
        return services;
    }
}