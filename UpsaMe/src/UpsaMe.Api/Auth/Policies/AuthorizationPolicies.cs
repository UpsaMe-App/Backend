namespace UpsaMe.UpsaMe.Api.Auth.Policies;

public static class AuthorizationPolicies
{
    public const string AdminsOnly = "AdminsOnly";
    public const string ModeratorsOrAbove = "ModeratorsOrAbove";

    public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(AdminsOnly, policy => policy.RequireRole(Roles.SuperAdmin));
            options.AddPolicy(ModeratorsOrAbove, policy => policy.RequireRole(Roles.SuperAdmin, Roles.Moderator));
            // Por defecto, Student accede a endpoints sin policy específica (pero con [Authorize]).
        });

        return services;
    }
}
