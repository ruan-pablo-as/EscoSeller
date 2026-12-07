using System.Net;
using System.Net.Http.Headers;
using EscoSeller.WebApi.IntegrationTests.Database;

namespace EscoSeller.WebApi.IntegrationTests.Api;

/// <summary>The API accepts only valid Supabase access tokens (docs/07).</summary>
[Collection(nameof(DatabaseTestsGroup))]
public sealed class AuthenticationTests(DatabaseFixture database) : IAsyncLifetime
{
    private static readonly Uri ProfileUrl = new("/api/me/profile", UriKind.Relative);
    private readonly ApiFactory _api = new(database);
    private Guid _customerLogin;

    public async ValueTask InitializeAsync() =>
        _customerLogin = await TestLogins.CreateConfirmedAsync(database, "Ana Teste", "41 99999-1111");

    public async ValueTask DisposeAsync() => await _api.DisposeAsync();

    [Fact]
    public async Task Request_WithValidToken_IsAccepted()
    {
        using var response = await GetProfileAsync(TestTokens.ValidFor(_customerLogin));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Request_WithoutToken_Returns401()
    {
        using var client = _api.CreateClient();

        using var response = await client.GetAsync(ProfileUrl, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("expired")]
    [InlineData("signed-with-unknown-key")]
    [InlineData("signed-with-shared-secret")]
    [InlineData("other-issuer")]
    [InlineData("other-audience")]
    [InlineData("anonymous-sign-in")]
    public async Task Request_WithInvalidToken_Returns401(string tokenProblem)
    {
        var token = TestTokens.Create(InvalidToken(tokenProblem, _customerLogin));

        using var response = await GetProfileAsync(token);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Request_WithMalformedToken_Returns401()
    {
        using var response = await GetProfileAsync("not-a-token");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task HealthCheck_DoesNotRequireLogin()
    {
        using var client = _api.CreateClient();

        using var response = await client.GetAsync(new Uri("/api/health", UriKind.Relative), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    private static TokenOptions InvalidToken(string tokenProblem, Guid authUserId) => tokenProblem switch
    {
        "expired" => new TokenOptions(authUserId) { ExpiresIn = TimeSpan.FromMinutes(-5) },
        "signed-with-unknown-key" => new TokenOptions(authUserId) { Signature = TestSignature.UnknownKey },
        "signed-with-shared-secret" => new TokenOptions(authUserId) { Signature = TestSignature.SharedSecret },
        "other-issuer" => new TokenOptions(authUserId) { Issuer = "https://fake-project.supabase.example/auth/v1" },
        "other-audience" => new TokenOptions(authUserId) { Audience = "anon" },
        "anonymous-sign-in" => new TokenOptions(authUserId) { IsAnonymous = true },
        _ => throw new ArgumentOutOfRangeException(nameof(tokenProblem), tokenProblem, null),
    };

    private async Task<HttpResponseMessage> GetProfileAsync(string token)
    {
        using var client = _api.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await client.GetAsync(ProfileUrl, TestContext.Current.CancellationToken);
    }
}
