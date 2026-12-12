using System.Net;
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

    // The browser asks first ("preflight") before a PUT with the login token; without these answers it never sends it.
    [Fact]
    public async Task Preflight_ForSavingTheProfileWithTheToken_IsAllowed()
    {
        await using var factory = CreateApiAllowingOnly(FrontendOrigin);
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Options, new Uri("/api/me/profile", UriKind.Relative));
        request.Headers.Add("Origin", FrontendOrigin);
        request.Headers.Add("Access-Control-Request-Method", "PUT");
        request.Headers.Add("Access-Control-Request-Headers", "authorization,content-type");

        using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        response.Headers.GetValues(AllowOriginHeader).ShouldBe([FrontendOrigin]);
        string.Join(',', response.Headers.GetValues("Access-Control-Allow-Methods")).ShouldContain("PUT");
        string.Join(',', response.Headers.GetValues("Access-Control-Allow-Headers")).ShouldContain("authorization", Case.Insensitive);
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
