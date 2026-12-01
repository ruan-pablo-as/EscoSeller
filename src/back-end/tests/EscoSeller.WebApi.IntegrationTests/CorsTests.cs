using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace EscoSeller.WebApi.IntegrationTests;

public sealed class CorsTests
{
    private const string FrontendOrigin = "https://app.example.test";
    private const string UnknownOrigin = "https://fake-site.example";
    private const string AllowOriginHeader = "Access-Control-Allow-Origin";
    private static readonly Uri HealthUrl = new("/api/health", UriKind.Relative);

    [Fact]
    public async Task Request_FromConfiguredFrontendOrigin_IsAllowed()
    {
        await using var factory = CreateApiAllowingOnly(FrontendOrigin);
        using var client = factory.CreateClient();

        using var response = await SendFromOriginAsync(client, FrontendOrigin);

        response.Headers.GetValues(AllowOriginHeader).ShouldBe([FrontendOrigin]);
    }

    [Fact]
    public async Task Request_FromUnknownOrigin_IsNotAllowed()
    {
        await using var factory = CreateApiAllowingOnly(FrontendOrigin);
        using var client = factory.CreateClient();

        using var response = await SendFromOriginAsync(client, UnknownOrigin);

        response.Headers.Contains(AllowOriginHeader).ShouldBeFalse();
    }

    [Fact]
    public async Task Request_FromOriginConfiguredWithTrailingSlash_IsAllowed()
    {
        await using var factory = CreateApiAllowingOnly($"{FrontendOrigin}/");
        using var client = factory.CreateClient();

        using var response = await SendFromOriginAsync(client, FrontendOrigin);

        response.Headers.GetValues(AllowOriginHeader).ShouldBe([FrontendOrigin]);
    }

    // "Testing" skips appsettings.Development.json, so the only allowed origin is the one set here.
    private static WebApplicationFactory<Program> CreateApiAllowingOnly(string origin) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
            .UseEnvironment("Testing")
            .UseSetting("Cors:AllowedOrigins:0", origin));

    private static async Task<HttpResponseMessage> SendFromOriginAsync(HttpClient client, string origin)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, HealthUrl);
        request.Headers.Add("Origin", origin);
        return await client.SendAsync(request, TestContext.Current.CancellationToken);
    }
}
