using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var cs = config.GetConnectionString("DefaultConnection")
                 ?? "Server=localhost;Database=UpsaMe;Trusted_Connection=True;TrustServerCertificate=True;";
        services.AddDbContext<UpsaMeDbContext>(opt => opt.UseSqlServer(cs));

        return services;
    }
}