namespace EscoSeller.WebApi.Configuration;

/// <summary>
/// Lets the browser call the API only from the front-end sites listed in Cors:AllowedOrigins
/// (env vars Cors__AllowedOrigins__0, __1...). CORS is not authentication (docs/07).
/// </summary>
public static class CorsSetup
{
    public const string FrontendPolicy = "Frontend";

    public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = ReadAllowedOrigins(configuration);

        services.AddCors(options => options.AddPolicy(FrontendPolicy, policy => policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .WithMethods("GET", "POST", "PUT", "DELETE")));

        return services;
    }

    // Browsers send the Origin header without a trailing slash, so "https://site.netlify.app/" would never match.
    private static string[] ReadAllowedOrigins(IConfiguration configuration)
    {
        var configuredOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        return [.. configuredOrigins.Select(origin => origin.TrimEnd('/'))];
    }
}
