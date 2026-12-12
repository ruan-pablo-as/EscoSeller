using System.Text.Json;
using EscoSeller.Domain;
using EscoSeller.WebApi.Errors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace EscoSeller.WebApi.IntegrationTests.Errors;

/// <summary>
/// A broken business rule becomes a 400 with the message in pt-BR (docs/05). The endpoints validate the input first, so
/// today no request reaches this path: the handler is called directly, with the API's own services.
/// </summary>
public sealed class RuleViolationHandlerTests
{
    [Fact]
    public async Task BrokenBusinessRule_BecomesA400WithItsMessage()
    {
        await using var api = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder.UseEnvironment("Testing"));
        var handler = new RuleViolationHandler(api.Services.GetRequiredService<IProblemDetailsService>());
        var httpContext = new DefaultHttpContext { RequestServices = api.Services };
        httpContext.Response.Body = new MemoryStream();

        var isHandled = await handler.TryHandleAsync(
            httpContext, new DomainRuleException("Informe um telefone com DDD."), TestContext.Current.CancellationToken);

        isHandled.ShouldBeTrue();
        httpContext.Response.StatusCode.ShouldBe(StatusCodes.Status400BadRequest);
        var problem = await ReadProblemAsync(httpContext.Response);
        problem.Title.ShouldBe("Confira os dados informados.");
        problem.Detail.ShouldBe("Informe um telefone com DDD.");
    }

    [Fact]
    public async Task AnyOtherError_IsLeftToTheDefaultHandler()
    {
        await using var api = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder.UseEnvironment("Testing"));
        var handler = new RuleViolationHandler(api.Services.GetRequiredService<IProblemDetailsService>());
        var httpContext = new DefaultHttpContext { RequestServices = api.Services };

        var isHandled = await handler.TryHandleAsync(
            httpContext, new InvalidOperationException("falha interna"), TestContext.Current.CancellationToken);

        isHandled.ShouldBeFalse();
    }

    private static async Task<ProblemDetails> ReadProblemAsync(HttpResponse response)
    {
        response.Body.Position = 0;
        var problem = await JsonSerializer.DeserializeAsync<ProblemDetails>(
            response.Body, JsonSerializerOptions.Web, TestContext.Current.CancellationToken);
        return problem.ShouldNotBeNull();
    }
}
