using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace EscoSeller.WebApi.IntegrationTests;

public sealed class HealthEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly Uri HealthUrl = new("/api/health", UriKind.Relative);

    [Fact]
    public async Task Health_WhenApiIsRunning_ReturnsHealthy()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(HealthUrl, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        body.ShouldBe("Healthy");
    }
}
