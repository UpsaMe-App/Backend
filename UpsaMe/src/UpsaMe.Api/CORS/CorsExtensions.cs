namespace UpsaMe.UpsaMe.Api.CORS;

public static class CorsExtensions
{
    private const string PolicyName = "UpsaMeCorsPolicy";

    public static IServiceCollection AddUpsaMeCors(this IServiceCollection services, IConfiguration config)
    {
        // Se leen los orígenes permitidos del appsettings.json (puedes listar varios separados por comas)
        var origins = config.GetSection("Cors:AllowedOrigins").Get<string[]>() 
                      ?? Array.Empty<string>();

        services.AddCors(options =>
        {
            options.AddPolicy(PolicyName, builder =>
            {
                builder.WithOrigins(origins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials(); // Necesario si usas JWT o cookies
            });
        });

        return services;
    }

    public static IApplicationBuilder UseUpsaMeCors(this IApplicationBuilder app)
    {
        app.UseCors(PolicyName);
        return app;
    }
}