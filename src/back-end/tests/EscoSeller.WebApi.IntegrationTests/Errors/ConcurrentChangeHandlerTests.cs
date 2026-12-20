using System.Text.Json;
using EscoSeller.Domain.Products;
using EscoSeller.WebApi.Errors;
using EscoSeller.WebApi.IntegrationTests.Database;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EscoSeller.WebApi.IntegrationTests.Errors;

/// <summary>
/// Two requests that read the same product before either of them saves: the second one gets a 409 (docs/04). It takes
/// requests milliseconds apart, so the conflict is made here with two database contexts. An edit on a page that was
/// opened before another change is tested in AdminProductEndpointsTests.
/// </summary>
[Collection(nameof(DatabaseTestsGroup))]
public sealed class ConcurrentChangeHandlerTests(DatabaseFixture database)
{
    private static readonly DateTimeOffset Now = new(2026, 12, 20, 12, 0, 0, TimeSpan.Zero);
    private static readonly ProductData Brownie = new("Brownie", null, 8m, IsMadeToOrder: false);

    [Fact]
    public async Task SecondOfTwoCrossedRequests_BecomesA409()
    {
        var conflict = await SaveInTwoCrossedRequestsAsync();
        await using var api = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder.UseEnvironment("Testing"));
        var handler = api.Services.GetServices<IExceptionHandler>().OfType<ConcurrentChangeHandler>().Single();
        var httpContext = new DefaultHttpContext { RequestServices = api.Services };
        httpContext.Response.Body = new MemoryStream();

        var isHandled = await handler.TryHandleAsync(httpContext, conflict, TestContext.Current.CancellationToken);

        isHandled.ShouldBeTrue();
        httpContext.Response.StatusCode.ShouldBe(StatusCodes.Status409Conflict);
        var problem = await ReadProblemAsync(httpContext.Response);
        problem.Detail.ShouldBe("Os dados mudaram depois que você abriu esta página. Recarregue e confira antes de salvar.");
    }

    private async Task<DbUpdateConcurrencyException> SaveInTwoCrossedRequestsAsync()
    {
        var cancellation = TestContext.Current.CancellationToken;
        await using var firstRequest = database.CreateContext();
        await using var secondRequest = database.CreateContext();
        var product = Product.CreateDraft(Brownie, Now);
        firstRequest.Products.Add(product);
        await firstRequest.SaveChangesAsync(cancellation);
        var sameProduct = await secondRequest.Products.SingleAsync(found => found.Id == product.Id, cancellation);

        product.Update(Brownie with { UnitPrice = 9m }, Now);
        await firstRequest.SaveChangesAsync(cancellation);
        sameProduct.Update(Brownie with { UnitPrice = 10m }, Now);

        return await Should.ThrowAsync<DbUpdateConcurrencyException>(() => secondRequest.SaveChangesAsync(cancellation));
    }

    private static async Task<ProblemDetails> ReadProblemAsync(HttpResponse response)
    {
        response.Body.Position = 0;
        var problem = await JsonSerializer.DeserializeAsync<ProblemDetails>(
            response.Body, JsonSerializerOptions.Web, TestContext.Current.CancellationToken);
        return problem.ShouldNotBeNull();
    }
}
