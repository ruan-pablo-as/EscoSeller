using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using EscoSeller.Application.Products;
using EscoSeller.WebApi.Configuration;
using EscoSeller.WebApi.IntegrationTests.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using SkiaSharp;

namespace EscoSeller.WebApi.IntegrationTests.Api;

/// <summary>The photos of a product in the owner panel (ADM-02), against the real database and photo conversion.</summary>
[Collection(nameof(DatabaseTestsGroup))]
public sealed class AdminProductImageEndpointsTests(DatabaseFixture database) : IAsyncLifetime
{
    private const string ProductsUrl = "/api/admin/products";
    private static readonly SaveProductRequest RedVelvet = new("Cookie Red Velvet", "Com chocolate branco", 12.50m, IsMadeToOrder: false);
    private static readonly JsonSerializerOptions ApiJson = new(JsonSerializerOptions.Web) { Converters = { JsonSetup.SnakeCaseEnums } };
    private readonly ApiFactory _api = new(database);
    private IAsyncDisposable? _ownerReset;
    private HttpClient? _ownerClient;

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    private HttpClient Owner => _ownerClient ?? throw new InvalidOperationException("The test did not start.");

    private FakeProductImageStorage Storage => _api.ImageStorage;

    public async ValueTask InitializeAsync()
    {
        var ownerLogin = await TestLogins.CreateConfirmedAsync(database, "Dono Teste", "41 94444-0101");
        _ownerReset = await TestLogins.MakeOwnerAsync(database, ownerLogin);
        _ownerClient = _api.CreateClient();
        _ownerClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.ValidFor(ownerLogin));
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
    public async Task AddImage_SavesAWebpOfAtMost800Pixels_AndMakesTheFirstOneTheCover_ADM02()
    {
        var product = await CreateProductAsync();

        using var response = await AddImageAsync(product.Id, TestPhotos.Png(1600, 1200));
        var withPhoto = await ReadAsync<ProductDetails>(response);

        var cover = withPhoto.Images.ShouldHaveSingleItem();
        cover.Url.ShouldStartWith($"https://photos.test/{product.Id}/");
        cover.Url.ShouldEndWith(".webp");
        using var codec = SKCodec.Create(new MemoryStream(Storage.FileAt(cover.Url)));
        codec.EncodedFormat.ShouldBe(SKEncodedImageFormat.Webp);
        (codec.Info.Width, codec.Info.Height).ShouldBe((800, 600));
        (await ListAsync()).Single(line => line.Id == product.Id).CoverImageUrl.ShouldBe(cover.Url);
    }

    [Fact]
    public async Task AddImage_ASmallPhoto_KeepsItsSize()
    {
        var product = await CreateProductAsync();

        using var response = await AddImageAsync(product.Id, TestPhotos.Png(40, 30));
        var withPhoto = await ReadAsync<ProductDetails>(response);

        using var saved = TestPhotos.Decode(Storage.FileAt(withPhoto.Images[0].Url));
        (saved.Width, saved.Height).ShouldBe((40, 30));
    }

    [Theory]
    [InlineData(1, false, false, false)]
    [InlineData(2, false, true, false)]
    [InlineData(3, false, true, true)]
    [InlineData(4, false, false, true)]
    [InlineData(5, true, false, false)]
    [InlineData(6, true, true, false)]
    [InlineData(7, true, true, true)]
    [InlineData(8, true, false, true)]
    public async Task AddImage_WithTheCameraOrientation_IsSavedUprightAndWithoutTheCameraData(
        ushort orientation, bool isTurned, bool redIsOnTheRight, bool redIsAtTheBottom)
    {
        var product = await CreateProductAsync();

        using var response = await AddImageAsync(product.Id, TestPhotos.JpegWithOrientation(orientation, 400, 200));
        var withPhoto = await ReadAsync<ProductDetails>(response);

        var file = Storage.FileAt(withPhoto.Images[0].Url);
        using var saved = TestPhotos.Decode(file);
        (saved.Width, saved.Height).ShouldBe(isTurned ? (200, 400) : (400, 200));
        var (left, right) = (saved.Width / 4, saved.Width * 3 / 4);
        var (top, bottom) = (saved.Height / 4, saved.Height * 3 / 4);
        IsMostlyRed(saved.GetPixel(redIsOnTheRight ? right : left, redIsAtTheBottom ? bottom : top)).ShouldBeTrue();
        IsMostlyRed(saved.GetPixel(redIsOnTheRight ? left : right, redIsAtTheBottom ? top : bottom)).ShouldBeFalse();
        Encoding.ASCII.GetString(file).ShouldNotContain("Exif");
    }

    [Fact]
    public async Task AddImage_OverTwentyFiveMegapixels_IsRefused()
    {
        var product = await CreateProductAsync();

        using var response = await AddImageAsync(product.Id, TestPhotos.Png(6000, 5000));

        await ShouldExplainAsync(response, "Não deu para abrir a foto. Envie um arquivo JPG, PNG ou WebP.");
        Storage.Files.ShouldBeEmpty();
    }

    [Fact]
    public async Task AddImage_AFileThatIsNotAPhoto_ExplainsWhatToSend()
    {
        var product = await CreateProductAsync();

        using var response = await AddImageAsync(product.Id, "não é uma foto"u8.ToArray());

        await ShouldExplainAsync(response, "Não deu para abrir a foto. Envie um arquivo JPG, PNG ou WebP.");
        Storage.Files.ShouldBeEmpty();
    }

    [Fact]
    public async Task AddImage_OverFiveMegabytes_ExplainsTheLimit()
    {
        var product = await CreateProductAsync();

        using var response = await AddImageAsync(product.Id, new byte[ProductImageFile.MaxUploadBytes + 1]);

        await ShouldExplainAsync(response, "Envie uma foto de até 5 MB.");
    }

    [Fact]
    public async Task AddImage_PastSixPhotos_IsRefusedAndSavesNoFile_ADM02()
    {
        var product = await CreateProductWithImagesAsync(6);

        using var response = await AddImageAsync(product.Id, TestPhotos.Png());

        await ShouldExplainAsync(response, "Cada produto pode ter até 6 fotos. Exclua uma antes de enviar outra.");
        Storage.Files.Count.ShouldBe(6);
    }

    [Fact]
    public async Task AddImage_ManyAtTheSameTime_KeepsEachPositionOnceAndNoFileWithoutAPhoto()
    {
        var product = await CreateProductAsync();

        var responses = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => AddImageAsync(product.Id, TestPhotos.Png())));
        var statusCodes = responses.Select(response => response.StatusCode).ToList();
        foreach (var response in responses)
        {
            response.Dispose();
        }

        statusCodes.ShouldAllBe(status => status == HttpStatusCode.OK || status == HttpStatusCode.Conflict);
        var saved = await GetAsync(product.Id);
        saved.Images.Count.ShouldBe(statusCodes.Count(status => status == HttpStatusCode.OK));
        Storage.Files.Count.ShouldBe(saved.Images.Count);
    }

    [Fact]
    public async Task ReorderImages_PutsThemInTheNewOrder_AndTheFirstIsTheCover_ADM02()
    {
        var product = await CreateProductWithImagesAsync(3);
        var (a, b, c) = (product.Images[0], product.Images[1], product.Images[2]);

        using var response = await ReorderAsync(product.Id, c.Id, a.Id, b.Id);
        var reordered = await ReadAsync<ProductDetails>(response);

        reordered.Images.ShouldBe([c, a, b]);
        (await GetAsync(product.Id)).Images.ShouldBe([c, a, b]);
        (await ListAsync()).Single(line => line.Id == product.Id).CoverImageUrl.ShouldBe(c.Url);
    }

    [Fact]
    public async Task ReorderImages_WithPhotosThePageDidNotShow_Returns409AndKeepsTheOrder()
    {
        var product = await CreateProductWithImagesAsync(2);
        var (a, b) = (product.Images[0], product.Images[1]);
        using var addedOnThePhone = await AddImageAsync(product.Id, TestPhotos.Png());

        using var response = await ReorderAsync(product.Id, b.Id, a.Id);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await GetAsync(product.Id)).Images.Take(2).ShouldBe([a, b]);
    }

    [Fact]
    public async Task RemoveImage_DeletesTheFile_AndTheNextOneBecomesTheCover_ADM02()
    {
        var product = await CreateProductWithImagesAsync(3);
        var (a, b, c) = (product.Images[0], product.Images[1], product.Images[2]);

        using var response = await RemoveImageAsync(product.Id, a.Id);
        var afterRemoval = await ReadAsync<ProductDetails>(response);

        afterRemoval.Images.ShouldBe([b, c]);
        Storage.Files.Count.ShouldBe(2);
        Should.Throw<KeyNotFoundException>(() => Storage.FileAt(a.Url));
    }

    [Fact]
    public async Task RemoveImage_SentAgain_GetsTheProductAsItIs()
    {
        var product = await CreateProductWithImagesAsync(2);
        using var firstRemoval = await RemoveImageAsync(product.Id, product.Images[0].Id);

        using var response = await RemoveImageAsync(product.Id, product.Images[0].Id);
        var current = await ReadAsync<ProductDetails>(response);

        current.Images.ShouldBe([product.Images[1]]);
    }

    [Fact]
    public async Task RemoveImage_TheOnlyPhotoOfAProductOnTheStorefront_ExplainsTheRule_RN01()
    {
        var product = await CreateProductWithImagesAsync(1);
        using var publication = await PublishAsync(product);
        publication.StatusCode.ShouldBe(HttpStatusCode.OK);

        using var response = await RemoveImageAsync(product.Id, product.Images[0].Id);

        await ShouldExplainAsync(response, "O produto aparece na vitrine e precisa de ao menos uma foto. Envie outra antes de excluir esta.");
        Storage.Files.Count.ShouldBe(1);
    }

    [Fact]
    public async Task RemoveImage_WhileTheProductIsPublished_KeepsThePhoto_RN24()
    {
        var product = await CreateProductWithImagesAsync(1);
        await using var scope = _api.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<IProductRepository>();
        var openedAsADraft = (await repository.FindAsync(product.Id, Cancellation)).ShouldNotBeNull();
        openedAsADraft.RemoveImage(product.Images[0].Id);

        using var publication = await PublishAsync(product);
        var saved = await repository.TrySaveImagesAsync(openedAsADraft, Cancellation);

        publication.StatusCode.ShouldBe(HttpStatusCode.OK);
        saved.ShouldBeFalse();
        (await GetAsync(product.Id)).Images.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task RemoveProduct_NeverSold_DeletesItsPhotoFiles_RN03()
    {
        var product = await CreateProductWithImagesAsync(2);

        using var response = await Owner.DeleteAsync($"{ProductsUrl}/{product.Id}", Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        Storage.Files.ShouldBeEmpty();
    }

    private static bool IsMostlyRed(SKColor color) => color.Red > 150 && color.Blue < 100;

    private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
        where T : class
    {
        response.StatusCode.ShouldBe(HttpStatusCode.OK, await response.Content.ReadAsStringAsync(Cancellation));
        var content = await response.Content.ReadFromJsonAsync<T>(ApiJson, Cancellation);
        return content.ShouldNotBeNull();
    }

    private static async Task ShouldExplainAsync(HttpResponseMessage response, string message)
    {
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(Cancellation);
        problem.ShouldNotBeNull().Detail.ShouldBe(message);
    }

    private async Task<ProductDetails> CreateProductAsync()
    {
        using var response = await Owner.PostAsJsonAsync(ProductsUrl, RedVelvet, Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<ProductDetails>(ApiJson, Cancellation)).ShouldNotBeNull();
    }

    private async Task<ProductDetails> CreateProductWithImagesAsync(int count)
    {
        var product = await CreateProductAsync();
        for (var photo = 0; photo < count; photo++)
        {
            using var response = await AddImageAsync(product.Id, TestPhotos.Png());
            product = await ReadAsync<ProductDetails>(response);
        }

        return product;
    }

    private Task<HttpResponseMessage> AddImageAsync(Guid productId, byte[] file) =>
        Owner.PostAsync($"{ProductsUrl}/{productId}/images", new ByteArrayContent(file), Cancellation);

    private Task<HttpResponseMessage> ReorderAsync(Guid productId, params Guid[] imageIds) =>
        Owner.PutAsJsonAsync($"{ProductsUrl}/{productId}/images", new ReorderProductImagesRequest(imageIds), Cancellation);

    private Task<HttpResponseMessage> PublishAsync(ProductDetails product) =>
        Owner.PutAsJsonAsync(
            $"{ProductsUrl}/{product.Id}/status",
            new ChangeProductStatusRequest(EscoSeller.Domain.Products.ProductStatus.Active, product.UpdatedAt),
            ApiJson,
            Cancellation);

    private Task<HttpResponseMessage> RemoveImageAsync(Guid productId, Guid imageId) =>
        Owner.DeleteAsync($"{ProductsUrl}/{productId}/images/{imageId}", Cancellation);

    private async Task<ProductDetails> GetAsync(Guid productId)
    {
        using var response = await Owner.GetAsync($"{ProductsUrl}/{productId}", Cancellation);
        return await ReadAsync<ProductDetails>(response);
    }

    private async Task<IReadOnlyList<ProductSummary>> ListAsync()
    {
        using var response = await Owner.GetAsync(ProductsUrl, Cancellation);
        return await ReadAsync<List<ProductSummary>>(response);
    }
}
