using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EscoSeller.Application.Products;
using EscoSeller.WebApi.IntegrationTests.Database;

namespace EscoSeller.WebApi.IntegrationTests.Api;

/// <summary>The body limits of the real server (Kestrel), which the in-memory test server does not apply (docs/07).</summary>
[Collection(nameof(DatabaseTestsGroup))]
public sealed class RequestSizeLimitTests(DatabaseFixture database) : IAsyncLifetime
{
    private readonly ApiFactory _api = new(database);
    private IAsyncDisposable? _ownerReset;
    private HttpClient? _ownerClient;

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    private HttpClient Owner => _ownerClient ?? throw new InvalidOperationException("The test did not start.");

    public async ValueTask InitializeAsync()
    {
        var ownerLogin = await TestLogins.CreateConfirmedAsync(database, "Dono Teste", "41 94444-0201");
        _ownerReset = await TestLogins.MakeOwnerAsync(database, ownerLogin);
        _api.UseKestrel(0);
        _ownerClient = _api.CreateClient();
        _ownerClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.ValidFor(ownerLogin));

        // The server refuses a big body without reading it and closes the connection. Without waiting for its answer
        // first, the client could still be sending and lose the 413 to a reset connection.
        _ownerClient.DefaultRequestHeaders.ExpectContinue = true;
    }

    public async ValueTask DisposeAsync()
    {
        _ownerClient?.Dispose();
        if (_ownerReset is not null)
        {
            await _ownerReset.DisposeAsync();
        }

        await _api.DisposeAsync();
    }

    [Fact]
    public async Task AJsonBodyBiggerThan64Kilobytes_IsRefusedBeforeItIsRead()
    {
        using var body = new StringContent(new string(' ', 65 * 1024), System.Text.Encoding.UTF8, "application/json");

        using var response = await Owner.PostAsync("/api/admin/products", body, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.RequestEntityTooLarge);
    }

    [Fact]
    public async Task APhotoJustOverFiveMegabytes_ReachesTheApiAndGetsTheLimitExplained()
    {
        var productId = await CreateProductAsync();

        using var response = await Owner.PostAsync($"/api/admin/products/{productId}/images", new ByteArrayContent(new byte[ProductImageFile.MaxUploadBytes + 1]), Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<Microsoft.AspNetCore.Mvc.ProblemDetails>(Cancellation);
        problem.ShouldNotBeNull().Detail.ShouldBe("Envie uma foto de até 5 MB.");
    }

    [Fact]
    public async Task APhotoRequestOverSixMegabytes_IsRefused()
    {
        var productId = await CreateProductAsync();

        using var response = await Owner.PostAsync($"/api/admin/products/{productId}/images", new ByteArrayContent(new byte[(6 * 1024 * 1024) + 1]), Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.RequestEntityTooLarge);
    }

    private async Task<Guid> CreateProductAsync()
    {
        using var body = new StringContent("""{"name":"Cookie de teste","description":null,"unitPrice":5.0,"isMadeToOrder":false}""", System.Text.Encoding.UTF8, "application/json");
        using var response = await Owner.PostAsync("/api/admin/products", body, Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<IdOnly>(Cancellation);
        return created.ShouldNotBeNull().Id;
    }

    private sealed record IdOnly(Guid Id);
}
