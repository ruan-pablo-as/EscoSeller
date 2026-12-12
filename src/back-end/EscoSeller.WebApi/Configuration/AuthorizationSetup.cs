using EscoSeller.WebApi.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace EscoSeller.WebApi.Configuration;

public static class AuthorizationSetup
{
    public static IServiceCollection AddAccessPolicies(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<IAuthorizationHandler, OwnerRequirementHandler>();
        services.AddScoped<IAuthorizationHandler, CustomerRequirementHandler>();

        services.AddAuthorizationBuilder()
            // Closed by default: an endpoint without its own rule still requires a login. Public ones say AllowAnonymous.
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(AuthorizationPolicies.AdminOnly, policy => policy.RequireAuthenticatedUser().AddRequirements(new OwnerRequirement()))
            .AddPolicy(AuthorizationPolicies.CustomerOnly, policy => policy.RequireAuthenticatedUser().AddRequirements(new CustomerRequirement()));

        return services;
    }
}
