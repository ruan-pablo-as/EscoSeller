namespace EscoSeller.WebApi.Configuration;

public static class RequestSizeSetup
{
    public const long MaxJsonBodyBytes = 64 * 1024;

    public static IWebHostBuilder LimitRequestBodies(this IWebHostBuilder webHost) =>
        webHost.ConfigureKestrel(kestrel => kestrel.Limits.MaxRequestBodySize = MaxJsonBodyBytes);
}
