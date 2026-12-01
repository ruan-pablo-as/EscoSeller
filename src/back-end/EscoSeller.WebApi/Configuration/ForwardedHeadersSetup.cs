using Microsoft.AspNetCore.HttpOverrides;

namespace EscoSeller.WebApi.Configuration;

/// <summary>
/// On Render, HTTPS ends at the platform proxy and the app receives plain HTTP.
/// The forwarded headers tell the app the original scheme and client IP.
/// </summary>
public static class ForwardedHeadersSetup
{
    public static IServiceCollection AddProxyForwardedHeaders(this IServiceCollection services)
    {
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

            // The platform proxy address is not known in advance, and the app is reachable only through it.
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });

        return services;
    }
}
