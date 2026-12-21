using System.Net;
using EscoSeller.Application.Products;
using EscoSeller.WebApi.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;

namespace EscoSeller.WebApi.IntegrationTests.ExternalServices;

/// <summary>What the API sends to Supabase Storage, as it is set up at startup (docs/05).</summary>
public sealed class SupabaseProductImageStorageTests : IDisposable
{
    private const string ProjectUrl = "https://projeto-teste.supabase.co";
    private const string SecretKey = "sb_secret_chave-de-teste";
    private readonly StorageStub _storage = new();

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public void Dispose() => _storage.Dispose();

    [Fact]
    public async Task Save_SendsTheWebpWithTheSecretKey_WithoutReplacingAnotherFile()
    {
        var images = Images();

        await images.SaveAsync("produto/foto.webp", [1, 2, 3], Cancellation);

        var request = _storage.Requests.ShouldHaveSingleItem();
        request.Method.ShouldBe(HttpMethod.Post);
        request.Url.ShouldBe($"{ProjectUrl}/storage/v1/object/product-images/produto/foto.webp");
        request.Headers["apikey"].ShouldBe(SecretKey);
        request.Headers["Authorization"].ShouldBe($"Bearer {SecretKey}");
        request.Headers["x-upsert"].ShouldBe("false");
        request.Headers["Cache-Control"].ShouldBe("max-age=86400");
        request.Headers["Content-Type"].ShouldBe("image/webp");
        request.Body.ShouldBe([1, 2, 3]);
    }

    [Fact]
    public async Task Save_WhenStorageRefuses_Throws()
    {
        _storage.AnswerWith(HttpStatusCode.BadRequest);

        await Should.ThrowAsync<HttpRequestException>(() => Images().SaveAsync("produto/foto.webp", [1], Cancellation));
    }

    [Fact]
    public async Task Delete_SendsEveryPathInOneRequest()
    {
        await Images().DeleteAsync(["produto/a.webp", "produto/b.webp"], Cancellation);

        var request = _storage.Requests.ShouldHaveSingleItem();
        request.Method.ShouldBe(HttpMethod.Delete);
        request.Url.ShouldBe($"{ProjectUrl}/storage/v1/object/product-images");
        System.Text.Encoding.UTF8.GetString(request.Body).ShouldBe("""{"prefixes":["produto/a.webp","produto/b.webp"]}""");
    }

    [Fact]
    public async Task Delete_WhenStorageAnswersWithAnError_DoesNotThrow()
    {
        _storage.AnswerWith(HttpStatusCode.InternalServerError);

        await Should.NotThrowAsync(() => Images().DeleteAsync(["produto/a.webp"], Cancellation));
    }

    [Fact]
    public async Task Delete_WhenStorageCannotBeReached_DoesNotThrow()
    {
        _storage.FailToConnect();

        await Should.NotThrowAsync(() => Images().DeleteAsync(["produto/a.webp"], Cancellation));
    }

    [Fact]
    public void PublicUrlOf_PointsToThePublicBucket()
    {
        Images().PublicUrlOf("produto/a.webp").ShouldBe($"{ProjectUrl}/storage/v1/object/public/product-images/produto/a.webp");
    }

    [Fact]
    public void Startup_InProductionWithoutTheSecretKey_Stops()
    {
        var error = Should.Throw<InvalidOperationException>(() => Images(Environments.Production, secretKey: null));

        error.Message.ShouldBe("Defina a variável Supabase__SecretKey (docs/08).");
    }

    private IProductImageStorage Images(string environment = "Testing", string? secretKey = SecretKey)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Supabase:Url"] = $"{ProjectUrl}/", ["Supabase:SecretKey"] = secretKey })
            .Build();
        var services = new ServiceCollection().AddLogging();
        services.AddProductImages(configuration, new HostingEnvironment { EnvironmentName = environment });
        services.AddHttpClient<IProductImageStorage, Infra.ExternalServices.Storage.SupabaseProductImageStorage>()
            .ConfigurePrimaryHttpMessageHandler(() => _storage);
        return services.BuildServiceProvider().GetRequiredService<IProductImageStorage>();
    }

    private sealed record SentRequest(HttpMethod Method, string Url, Dictionary<string, string> Headers, byte[] Body);

    private sealed class StorageStub : HttpMessageHandler
    {
        private HttpStatusCode _answer = HttpStatusCode.OK;
        private bool _isDown;

        public List<SentRequest> Requests { get; } = [];

        public void AnswerWith(HttpStatusCode answer) => _answer = answer;

        public void FailToConnect() => _isDown = true;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (_isDown)
            {
                throw new HttpRequestException("Connection refused.");
            }

            var headers = request.Headers.Concat(request.Content?.Headers ?? Enumerable.Empty<KeyValuePair<string, IEnumerable<string>>>())
                .ToDictionary(header => header.Key, header => string.Join(", ", header.Value));
            var body = request.Content is null ? [] : await request.Content.ReadAsByteArrayAsync(cancellationToken);
            Requests.Add(new SentRequest(request.Method, request.RequestUri!.ToString(), headers, body));
            return new HttpResponseMessage(_answer);
        }
    }
}
