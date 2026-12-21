using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using EscoSeller.Application;
using EscoSeller.Application.Products;
using EscoSeller.Domain.Products;
using EscoSeller.WebApi.Configuration;
using EscoSeller.WebApi.IntegrationTests.Database;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace EscoSeller.WebApi.IntegrationTests.Api;

/// <summary>The catalog and the stock in the owner panel (ADM-01, 03, 04, 05), against the real database.</summary>
[Collection(nameof(DatabaseTestsGroup))]
public sealed class AdminProductEndpointsTests(DatabaseFixture database) : IAsyncLifetime
{
    private const string ProductsUrl = "/api/admin/products";
    private const string ProductionUrl = "/api/admin/stock/production";
    private static readonly SaveProductRequest RedVelvet = new("Cookie Red Velvet", "Com chocolate branco", 12.50m, IsMadeToOrder: false);
    private static readonly JsonSerializerOptions ApiJson = new(JsonSerializerOptions.Web) { Converters = { JsonSetup.SnakeCaseEnums } };
    private readonly ApiFactory _api = new(database);
    private Guid _ownerLogin;
    private IAsyncDisposable? _ownerReset;
    private HttpClient? _ownerClient;

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    private HttpClient Owner => _ownerClient ?? throw new InvalidOperationException("The test did not start.");

    public static TheoryData<string, string> EveryAdminEndpoint => new()
    {
        { "GET", ProductsUrl },
        { "POST", ProductsUrl },
        { "GET", $"{ProductsUrl}/{Guid.Empty}" },
        { "PUT", $"{ProductsUrl}/{Guid.Empty}" },
        { "DELETE", $"{ProductsUrl}/{Guid.Empty}" },
        { "PUT", $"{ProductsUrl}/{Guid.Empty}/status" },
        { "GET", $"{ProductsUrl}/{Guid.Empty}/stock-movements" },
        { "POST", $"{ProductsUrl}/{Guid.Empty}/stock-adjustments" },
        { "POST", ProductionUrl },
        { "POST", $"{ProductsUrl}/{Guid.Empty}/images" },
        { "PUT", $"{ProductsUrl}/{Guid.Empty}/images" },
        { "DELETE", $"{ProductsUrl}/{Guid.Empty}/images/{Guid.Empty}" },
    };

    public static TheoryData<string, string, object?> EveryOperationOnAProduct => new()
    {
        { "GET", "", null },
        { "PUT", "", RedVelvet },
        { "DELETE", "", null },
        { "PUT", "/status", new { status = "active" } },
        { "GET", "/stock-movements", null },
        { "POST", "/stock-adjustments", new AdjustStockRequest(CountedQuantity: 3, ExpectedStockQuantity: 0, Notes: null) },
        { "POST", "/images", null },
        { "PUT", "/images", new ReorderProductImagesRequest([]) },
        { "DELETE", $"/images/{Guid.NewGuid()}", null },
    };

    public async ValueTask InitializeAsync()
    {
        _ownerLogin = await TestLogins.CreateConfirmedAsync(database, "Dono Teste", "41 94444-0001");
        _ownerReset = await TestLogins.MakeOwnerAsync(database, _ownerLogin);
        _ownerClient = ClientOf(_ownerLogin);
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

    [Theory]
    [MemberData(nameof(EveryAdminEndpoint))]
    public async Task EveryEndpoint_RefusesACustomerAndAVisitor(string method, string url)
    {
        var customerLogin = await TestLogins.CreateConfirmedAsync(database, "Cliente Teste", "41 94444-0002");
        using var customer = ClientOf(customerLogin);
        using var visitor = _api.CreateClient();

        using var customerResponse = await SendAsync(customer, method, url);
        using var visitorResponse = await SendAsync(visitor, method, url);

        customerResponse.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        visitorResponse.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [MemberData(nameof(EveryOperationOnAProduct))]
    public async Task EveryOperation_OnAProductThatDoesNotExist_Returns404(string method, string path, object? body)
    {
        using var response = await SendAsync(Owner, method, $"{ProductsUrl}/{Guid.NewGuid()}{path}", body);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateProduct_ReturnsADraftWithTheGeneratedCode_RN01_RN20()
    {
        using var response = await Owner.PostAsJsonAsync(ProductsUrl, RedVelvet, Cancellation);
        var product = await ReadAsync<ProductDetails>(response);
        var savedProduct = await GetProductAsync(product.Id);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        product.Code.ShouldMatch(@"^EC\d{3,}$");
        product.Status.ShouldBe(ProductStatus.Draft);
        product.CanBeDeleted.ShouldBeTrue();
        savedProduct.ShouldBeEquivalentTo(product);
    }

    [Fact]
    public async Task CreateProduct_WithInvalidData_Returns400ForEachField()
    {
        using var response = await Owner.PostAsJsonAsync(ProductsUrl, new SaveProductRequest("", null, 0, IsMadeToOrder: false), Cancellation);
        var problem = await ReadAsync<HttpValidationProblemDetails>(response);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.Errors.Keys.ShouldBe(["name", "unitPrice"], ignoreOrder: true);
    }

    [Fact]
    public async Task ListProducts_ShowsTheStatusAsText()
    {
        var product = await CreateProductAsync(RedVelvet);

        var list = await Owner.GetFromJsonAsync<JsonElement>(ProductsUrl, Cancellation);

        var line = list.EnumerateArray().Single(item => item.GetProperty("id").GetGuid() == product.Id);
        line.GetProperty("status").GetString().ShouldBe("draft");
        line.GetProperty("unitPrice").GetDecimal().ShouldBe(12.50m);
    }

    [Fact]
    public async Task UpdateProduct_SavesTheNewData()
    {
        var product = await CreateProductAsync(RedVelvet);

        using var response = await UpdateAsync(product, new SaveProductRequest("Cookie Tradicional", null, 10m, IsMadeToOrder: true));
        var saved = await GetProductAsync(product.Id);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        saved.ShouldBeEquivalentTo(product with
        {
            Name = "Cookie Tradicional",
            Description = null,
            UnitPrice = 10m,
            IsMadeToOrder = true,
            UpdatedAt = saved.UpdatedAt,
        });
    }

    [Fact]
    public async Task UpdateProduct_OnAPageOpenedBeforeAnotherChange_Returns409AndKeepsThatChange()
    {
        var productOnTheComputer = await CreateProductAsync(RedVelvet);
        using var savedOnThePhone = await UpdateAsync(productOnTheComputer, RedVelvet with { UnitPrice = 15m });

        using var response = await UpdateAsync(productOnTheComputer, RedVelvet with { Description = "Nova descrição" });
        var problem = await ReadAsync<ProblemDetails>(response);

        savedOnThePhone.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        problem.Detail.ShouldBe("Os dados mudaram depois que você abriu esta página. Recarregue e confira antes de salvar.");
        (await GetProductAsync(productOnTheComputer.Id)).UnitPrice.ShouldBe(15m);
    }

    [Fact]
    public async Task UpdateProduct_WithoutSayingWhichVersionWasOnTheScreen_Returns409()
    {
        var product = await CreateProductAsync(RedVelvet);

        using var response = await Owner.PutAsJsonAsync($"{ProductsUrl}/{product.Id}", RedVelvet, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task UpdateProduct_AgainWithTheAnswerOfTheLastSave_IsAccepted()
    {
        var created = await CreateProductAsync(RedVelvet);
        using var firstResponse = await UpdateAsync(created, RedVelvet with { UnitPrice = 13m });
        var firstAnswer = await ReadAsync<ProductDetails>(firstResponse);

        using var secondResponse = await UpdateAsync(firstAnswer, RedVelvet with { UnitPrice = 14m });

        secondResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task UpdateProduct_AfterOnlyTheStockChanged_IsAccepted()
    {
        var product = await CreateProductAsync(RedVelvet);
        using var production = await RegisterProductionAsync(new ProducedItem(product.Id, 24));

        using var response = await UpdateAsync(product, RedVelvet with { UnitPrice = 13m });

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await GetProductAsync(product.Id)).StockQuantity.ShouldBe(24);
    }

    [Fact]
    public async Task UpdateProduct_ToMadeToOrderAndBack_KeepsTheStock_RN21()
    {
        var product = await CreateProductAsync(RedVelvet);
        using var production = await RegisterProductionAsync(new ProducedItem(product.Id, 24));

        using var madeToOrderResponse = await UpdateAsync(product, RedVelvet with { IsMadeToOrder = true });
        var madeToOrder = await ReadAsync<ProductDetails>(madeToOrderResponse);
        using var backResponse = await UpdateAsync(madeToOrder, RedVelvet);
        var back = await ReadAsync<ProductDetails>(backResponse);

        madeToOrder.IsMadeToOrder.ShouldBeTrue();
        back.IsMadeToOrder.ShouldBeFalse();
        back.StockQuantity.ShouldBe(24);
    }

    [Fact]
    public async Task ChangeStatus_ToActive_PublishesTheProductAsSoldOut_RN02()
    {
        var product = await CreateProductWithAPhotoAsync(RedVelvet);

        using var response = await ChangeStatusAsync(product, "active");
        var published = await ReadAsync<ProductDetails>(response);

        published.Status.ShouldBe(ProductStatus.Active);
        published.IsSoldOut.ShouldBeTrue();
    }

    [Fact]
    public async Task ChangeStatus_ToActive_WithStock_IsNotSoldOut_RN02()
    {
        var product = await CreateProductWithAPhotoAsync(RedVelvet);
        using var production = await RegisterProductionAsync(new ProducedItem(product.Id, 24));

        using var response = await ChangeStatusAsync(product, "active");
        var published = await ReadAsync<ProductDetails>(response);

        published.IsSoldOut.ShouldBeFalse();
    }

    [Fact]
    public async Task ChangeStatus_ToActiveWithoutPhotos_ExplainsTheRule_RN01()
    {
        var product = await CreateProductAsync(RedVelvet);

        using var response = await ChangeStatusAsync(product, "active");
        var problem = await ReadAsync<ProblemDetails>(response);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.Detail.ShouldBe("Envie ao menos uma foto antes de mostrar o produto na vitrine.");
    }

    [Fact]
    public async Task ChangeStatus_FromPublishedToDraft_ExplainsTheRule_RN01()
    {
        var product = await CreateProductWithAPhotoAsync(RedVelvet);
        using var publication = await ChangeStatusAsync(product, "active");
        var published = await ReadAsync<ProductDetails>(publication);

        using var response = await ChangeStatusAsync(published, "draft");
        var problem = await ReadAsync<ProblemDetails>(response);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.Detail.ShouldBe("Um produto que já saiu do rascunho não volta a ele.");
    }

    [Fact]
    public async Task ChangeStatus_OnAPageOpenedBeforeAnotherChange_Returns409AndKeepsThatChange()
    {
        var productOnTheComputer = await CreateProductAsync(RedVelvet);
        using var discontinuedOnThePhone = await ChangeStatusAsync(productOnTheComputer, "discontinued");

        using var response = await ChangeStatusAsync(productOnTheComputer, "inactive");

        discontinuedOnThePhone.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await GetProductAsync(productOnTheComputer.Id)).Status.ShouldBe(ProductStatus.Discontinued);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("sold_out")]
    public async Task ChangeStatus_WithAnUnknownStatus_Returns400(string? status)
    {
        var product = await CreateProductAsync(RedVelvet);

        using var response = await ChangeStatusAsync(product, status);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task RegisterProduction_AddsToTheStockOfEveryProduct_RN23()
    {
        var redVelvet = await CreateProductAsync(RedVelvet);
        var brownie = await CreateProductAsync(RedVelvet with { Name = "Brownie" });

        using var response = await RegisterProductionAsync(new ProducedItem(redVelvet.Id, 24), new ProducedItem(brownie.Id, 12));

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await GetProductAsync(redVelvet.Id)).StockQuantity.ShouldBe(24);
        (await GetProductAsync(brownie.Id)).StockQuantity.ShouldBe(12);
    }

    [Fact]
    public async Task RegisterProduction_WithAMadeToOrderProduct_AddsNothing_RN21()
    {
        var redVelvet = await CreateProductAsync(RedVelvet);
        var partyCake = await CreateProductAsync(RedVelvet with { Name = "Bolo de festa", IsMadeToOrder = true });

        using var response = await RegisterProductionAsync(new ProducedItem(redVelvet.Id, 24), new ProducedItem(partyCake.Id, 1));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await GetProductAsync(redVelvet.Id)).StockQuantity.ShouldBe(0);
    }

    [Fact]
    public async Task RegisterProduction_WithAnUnknownProduct_Returns400()
    {
        using var response = await RegisterProductionAsync(new ProducedItem(Guid.NewGuid(), 24));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ApplyStockMovements_WhenOneFails_UndoesTheOthers_RN23()
    {
        var (changesFirst, failsLater) = await CreateTwoProductsInIdOrderAsync();
        using var production = await RegisterProductionAsync(new ProducedItem(failsLater, 3));
        await using var scope = _api.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<IProductRepository>();
        var addition = (await FindAsync(repository, changesFirst)).CreateProductionMovement(5, _ownerLogin);
        var withdrawalOfAll = (await FindAsync(repository, failsLater)).CreateRecountMovement(0, notes: null, _ownerLogin);
        using var recountInTheMeantime = await RecountAsync(failsLater, stockOnThePage: 3, countedQuantity: 2);

        var wasApplied = await repository.ApplyStockMovementsAsync([addition, withdrawalOfAll], Cancellation);

        wasApplied.ShouldBeFalse();
        (await GetProductAsync(changesFirst)).StockQuantity.ShouldBe(0);
        (await GetProductAsync(failsLater)).StockQuantity.ShouldBe(2);
    }

    [Fact]
    public async Task ApplyRecount_AfterTheStockChanged_SavesNothing_RN23()
    {
        var product = await CreateProductAsync(RedVelvet);
        using var production = await RegisterProductionAsync(new ProducedItem(product.Id, 5));
        await using var scope = _api.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<IProductRepository>();
        var productAsRead = await FindAsync(repository, product.Id);
        var recount = productAsRead.CreateRecountMovement(3, notes: null, _ownerLogin);
        using var recountInTheMeantime = await RecountAsync(product.Id, stockOnThePage: 5, countedQuantity: 4);

        var wasApplied = await repository.ApplyRecountAsync(recount, productAsRead.StockQuantity, Cancellation);

        wasApplied.ShouldBeFalse();
        (await GetProductAsync(product.Id)).StockQuantity.ShouldBe(4);
        (await GetStockMovementsAsync(product.Id)).TotalCount.ShouldBe(2);
    }

    [Fact]
    public async Task Recount_AppearsInTheHistoryAsTheDifference_NewestFirst_RN23()
    {
        var product = await CreateProductAsync(RedVelvet);
        using var production = await RegisterProductionAsync(new ProducedItem(product.Id, 24));
        using var recount = await RecountAsync(product.Id, stockOnThePage: 24, countedQuantity: 22, "Quebrados");

        var history = await GetStockMovementsAsync(product.Id);

        recount.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await GetProductAsync(product.Id)).StockQuantity.ShouldBe(22);
        history.TotalCount.ShouldBe(2);
        history.Items.Select(entry => (entry.QuantityChange, entry.Reason, entry.Notes)).ShouldBe(
        [
            (-2, StockMovementReason.Adjustment, "Quebrados"),
            (24, StockMovementReason.Production, null),
        ]);
    }

    [Fact]
    public async Task StockMovements_AreSignedByTheLoginOfTheToken()
    {
        var product = await CreateProductAsync(RedVelvet);
        using var production = await RegisterProductionAsync(new ProducedItem(product.Id, 24));
        using var recount = await RecountAsync(product.Id, stockOnThePage: 24, countedQuantity: 22);

        var authors = await ReadMovementAuthorsAsync(product.Id);

        authors.ShouldBe([_ownerLogin, _ownerLogin]);
    }

    [Fact]
    public async Task ListStockMovements_OnTheSecondPage_SkipsTheFirstOnes()
    {
        var product = await CreateProductAsync(RedVelvet);
        using var production = await RegisterProductionAsync(new ProducedItem(product.Id, 24));
        using var recount = await RecountAsync(product.Id, stockOnThePage: 24, countedQuantity: 22);

        var secondPage = await GetStockMovementsAsync(product.Id, "?page=2&pageSize=1");

        secondPage.TotalCount.ShouldBe(2);
        secondPage.Items.ShouldHaveSingleItem().QuantityChange.ShouldBe(24);
    }

    [Fact]
    public async Task Recount_ManyAtTheSameTime_SavesOnlyOne_RN23()
    {
        var product = await CreateProductAsync(RedVelvet);
        using var production = await RegisterProductionAsync(new ProducedItem(product.Id, 5));

        var differentCounts = Enumerable.Range(10, 12);

        var recounts = await Task.WhenAll(differentCounts.Select(count => RecountAsync(product.Id, stockOnThePage: 5, countedQuantity: count)));

        recounts.Count(response => response.StatusCode == HttpStatusCode.NoContent).ShouldBe(1);
        recounts.Count(response => response.StatusCode == HttpStatusCode.Conflict).ShouldBe(11);
        var stock = (await GetProductAsync(product.Id)).StockQuantity;
        differentCounts.ShouldContain(stock);
        (await GetStockMovementsAsync(product.Id)).Items.Sum(entry => entry.QuantityChange).ShouldBe(stock);
    }

    [Fact]
    public async Task Recount_AfterAMovementTheOwnerDidNotSee_IsRefusedAndKeepsIt_D83()
    {
        var product = await CreateProductAsync(RedVelvet);
        using var production = await RegisterProductionAsync(new ProducedItem(product.Id, 10));
        using var productionInAnotherTab = await RegisterProductionAsync(new ProducedItem(product.Id, 5));

        using var response = await RecountAsync(product.Id, stockOnThePage: 10, countedQuantity: 8);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await GetProductAsync(product.Id)).StockQuantity.ShouldBe(15);
        (await GetStockMovementsAsync(product.Id)).TotalCount.ShouldBe(2);
    }

    [Fact]
    public async Task Recount_SentAgainAfterSaving_SavesItOnceAndSaysTheStockIsTheCount_D83()
    {
        var product = await CreateProductAsync(RedVelvet);
        using var production = await RegisterProductionAsync(new ProducedItem(product.Id, 24));
        using var first = await RecountAsync(product.Id, stockOnThePage: 24, countedQuantity: 22);

        using var sentAgain = await RecountAsync(product.Id, stockOnThePage: 24, countedQuantity: 22);
        var problem = await ReadAsync<ProblemDetails>(sentAgain);

        first.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        sentAgain.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.Detail.ShouldBe("O estoque já é 22.");
        (await GetStockMovementsAsync(product.Id)).TotalCount.ShouldBe(2);
    }

    [Fact]
    public async Task Recount_ToTheSameStock_ExplainsThatNothingChanged_RN23()
    {
        var product = await CreateProductAsync(RedVelvet);
        using var production = await RegisterProductionAsync(new ProducedItem(product.Id, 5));

        using var response = await RecountAsync(product.Id, stockOnThePage: 5, countedQuantity: 5);
        var problem = await ReadAsync<ProblemDetails>(response);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.Detail.ShouldBe("O estoque já é 5.");
    }

    [Fact]
    public async Task RemoveProduct_NeverSold_DeletesItAndItsMovements_RN03()
    {
        var product = await CreateProductAsync(RedVelvet);
        using var production = await RegisterProductionAsync(new ProducedItem(product.Id, 5));

        var removal = await RemoveAsync(product.Id);
        using var afterwards = await Owner.GetAsync(new Uri($"{ProductsUrl}/{product.Id}", UriKind.Relative), Cancellation);

        removal.Outcome.ShouldBe(ProductRemovalOutcome.Deleted);
        afterwards.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await ReadMovementAuthorsAsync(product.Id)).ShouldBeEmpty();
    }

    [Fact]
    public async Task RemoveProduct_AlreadyOrdered_DiscontinuesIt_RN03()
    {
        var product = await CreateProductAsync(RedVelvet);
        await InsertOrderOfAsync(product.Id);

        var removal = await RemoveAsync(product.Id);
        var afterwards = await GetProductAsync(product.Id);

        removal.Outcome.ShouldBe(ProductRemovalOutcome.Discontinued);
        afterwards.Status.ShouldBe(ProductStatus.Discontinued);
        afterwards.CanBeDeleted.ShouldBeFalse();
    }

    [Fact]
    public async Task RemoveProduct_AlreadyOrdered_KeepsItsPhotos_RN03()
    {
        var product = await CreateProductWithAPhotoAsync(RedVelvet);
        await InsertOrderOfAsync(product.Id);

        await RemoveAsync(product.Id);
        var afterwards = await GetProductAsync(product.Id);

        afterwards.Images.ShouldBe(product.Images);
        _api.ImageStorage.Files.Count.ShouldBe(1);
    }

    [Fact]
    public async Task RemoveProduct_GivenAsLoyaltyCredit_DiscontinuesIt_RN03()
    {
        var product = await CreateProductAsync(RedVelvet);
        await InsertLoyaltyCreditOfAsync(product.Id);

        var removal = await RemoveAsync(product.Id);

        removal.Outcome.ShouldBe(ProductRemovalOutcome.Discontinued);
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, string method, string url, object? body = null)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), url);
        request.Content = JsonContent.Create(body ?? new { });
        return await client.SendAsync(request, Cancellation);
    }

    private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
        where T : class
    {
        var content = await response.Content.ReadFromJsonAsync<T>(ApiJson, Cancellation);
        return content.ShouldNotBeNull();
    }

    private static async Task<Product> FindAsync(IProductRepository repository, Guid productId)
    {
        var product = await repository.FindAsync(productId, Cancellation);
        return product.ShouldNotBeNull();
    }

    private HttpClient ClientOf(Guid login)
    {
        var client = _api.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.ValidFor(login));
        return client;
    }

    private async Task<ProductDetails> CreateProductAsync(SaveProductRequest request)
    {
        using var response = await Owner.PostAsJsonAsync(ProductsUrl, request, Cancellation);
        return await ReadAsync<ProductDetails>(response);
    }

    private async Task<ProductDetails> CreateProductWithAPhotoAsync(SaveProductRequest request)
    {
        var product = await CreateProductAsync(request);
        using var photo = new ByteArrayContent(TestPhotos.Png());
        using var response = await Owner.PostAsync($"{ProductsUrl}/{product.Id}/images", photo, Cancellation);
        return await ReadAsync<ProductDetails>(response);
    }

    /// <summary>The repository changes the stock in id order, so a test can choose which product changes first.</summary>
    private async Task<(Guid First, Guid Second)> CreateTwoProductsInIdOrderAsync()
    {
        var oneProduct = await CreateProductAsync(RedVelvet);
        var anotherProduct = await CreateProductAsync(RedVelvet);
        return oneProduct.Id < anotherProduct.Id ? (oneProduct.Id, anotherProduct.Id) : (anotherProduct.Id, oneProduct.Id);
    }

    /// <summary>Saves the product the way a page does: with the UpdatedAt of the product it was showing.</summary>
    private Task<HttpResponseMessage> UpdateAsync(ProductDetails productOnThePage, SaveProductRequest newData) =>
        Owner.PutAsJsonAsync(
            $"{ProductsUrl}/{productOnThePage.Id}", newData with { ExpectedUpdatedAt = productOnThePage.UpdatedAt }, Cancellation);

    private async Task<ProductDetails> GetProductAsync(Guid productId)
    {
        var product = await Owner.GetFromJsonAsync<ProductDetails>($"{ProductsUrl}/{productId}", ApiJson, Cancellation);
        return product.ShouldNotBeNull();
    }

    private async Task<Page<StockMovementEntry>> GetStockMovementsAsync(Guid productId, string query = "")
    {
        var page = await Owner.GetFromJsonAsync<Page<StockMovementEntry>>($"{ProductsUrl}/{productId}/stock-movements{query}", ApiJson, Cancellation);
        return page.ShouldNotBeNull();
    }

    /// <summary>The status goes as text, so a test can also send one that does not exist.</summary>
    private Task<HttpResponseMessage> ChangeStatusAsync(ProductDetails productOnThePage, string? status) =>
        Owner.PutAsJsonAsync(
            $"{ProductsUrl}/{productOnThePage.Id}/status", new { status, expectedUpdatedAt = productOnThePage.UpdatedAt }, Cancellation);

    private Task<HttpResponseMessage> RegisterProductionAsync(params ProducedItem[] items) =>
        Owner.PostAsJsonAsync(ProductionUrl, new RegisterProductionRequest(items), Cancellation);

    /// <summary>Recounts the way a page does: with the stock it showed when the owner started counting.</summary>
    private Task<HttpResponseMessage> RecountAsync(Guid productId, int stockOnThePage, int countedQuantity, string? notes = null) =>
        Owner.PostAsJsonAsync(
            $"{ProductsUrl}/{productId}/stock-adjustments", new AdjustStockRequest(countedQuantity, stockOnThePage, notes), Cancellation);

    private async Task<ProductRemoval> RemoveAsync(Guid productId)
    {
        using var response = await Owner.DeleteAsync(new Uri($"{ProductsUrl}/{productId}", UriKind.Relative), Cancellation);
        return await ReadAsync<ProductRemoval>(response);
    }

    private async Task<IReadOnlyList<Guid>> ReadMovementAuthorsAsync(Guid productId)
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        return await scope.QueryAsync(
            "select created_by from stock_movements where product_id = @product",
            row => row.GetGuid(0),
            new NpgsqlParameter("product", productId));
    }

    private Task InsertOrderOfAsync(Guid productId) =>
        database.ExecuteAndCommitAsync(
            """
            with customer as (insert into customers (full_name) values ('Cliente do pedido') returning id),
                 new_order as (
                     insert into orders (customer_id, created_by, origin, status, total_amount)
                     select id, @owner, 'admin', 'awaiting_customer_approval', 12.50 from customer returning id)
            insert into order_items (order_id, product_id, product_name, unit_price, quantity, delivery_date, requires_owner_contact)
            select id, @product, 'Cookie Red Velvet', 12.50, 1, current_date, false from new_order
            """,
            new NpgsqlParameter("owner", _ownerLogin),
            new NpgsqlParameter("product", productId));

    private Task InsertLoyaltyCreditOfAsync(Guid productId) =>
        database.ExecuteAndCommitAsync(
            """
            with customer as (insert into customers (full_name, balance) values ('Cliente fiel', 12.50) returning id)
            insert into credits (customer_id, amount, reason, product_id, created_by)
            select id, 12.50, 'loyalty', @product, @owner from customer
            """,
            new NpgsqlParameter("owner", _ownerLogin),
            new NpgsqlParameter("product", productId));
}
