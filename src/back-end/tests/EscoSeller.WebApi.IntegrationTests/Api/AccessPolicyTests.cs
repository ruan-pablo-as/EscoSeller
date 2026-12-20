using System.Security.Claims;
using EscoSeller.WebApi.Authorization;
using EscoSeller.WebApi.IntegrationTests.Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace EscoSeller.WebApi.IntegrationTests.Api;

/// <summary>
/// Who passes the AdminOnly and CustomerOnly policies, read from the database, and that no endpoint of an area forgets the
/// policy of that area (docs/05).
/// </summary>
[Collection(nameof(DatabaseTestsGroup))]
public sealed class AccessPolicyTests(DatabaseFixture database) : IAsyncDisposable
{
    private readonly ApiFactory _api = new(database);

    public async ValueTask DisposeAsync() => await _api.DisposeAsync();

    [Fact]
    public async Task AdminOnly_AcceptsTheOwner()
    {
        var login = await TestLogins.CreateConfirmedAsync(database, "Dono Teste", "41 92222-0001");
        await using var owner = await TestLogins.MakeOwnerAsync(database, login);

        var isAllowed = await IsAllowedAsync(login, AuthorizationPolicies.AdminOnly);

        isAllowed.ShouldBeTrue();
    }

    [Fact]
    public async Task AdminOnly_RefusesACustomer()
    {
        var login = await TestLogins.CreateConfirmedAsync(database, "Cliente Teste", "41 92222-0002");

        var isAllowed = await IsAllowedAsync(login, AuthorizationPolicies.AdminOnly);

        isAllowed.ShouldBeFalse();
    }

    [Fact]
    public async Task CustomerOnly_AcceptsTheOwnerToo_D64()
    {
        var login = await TestLogins.CreateConfirmedAsync(database, "Dono Teste", "41 92222-0003");
        await using var owner = await TestLogins.MakeOwnerAsync(database, login);

        var isAllowed = await IsAllowedAsync(login, AuthorizationPolicies.CustomerOnly);

        isAllowed.ShouldBeTrue();
    }

    [Fact]
    public async Task CustomerOnly_RefusesALoginWithoutCustomer()
    {
        var isAllowed = await IsAllowedAsync(Guid.NewGuid(), AuthorizationPolicies.CustomerOnly);

        isAllowed.ShouldBeFalse();
    }

    [Fact]
    public async Task CustomerOnly_RefusesAnAnonymizedCustomer_RN19()
    {
        var login = await TestLogins.CreateConfirmedAsync(database, "Cliente Removido", "41 92222-0004");
        await database.ExecuteAndCommitAsync(
            "update customers set anonymized_at = now() where auth_user_id = @login",
            new NpgsqlParameter("login", login));

        var isAllowed = await IsAllowedAsync(login, AuthorizationPolicies.CustomerOnly);

        isAllowed.ShouldBeFalse();
    }

    [Theory]
    [InlineData("/api/admin/", AuthorizationPolicies.AdminOnly)]
    [InlineData("/api/me/", AuthorizationPolicies.CustomerOnly)]
    public void EveryEndpointOfAnArea_RequiresThePolicyOfTheArea(string areaPath, string policy)
    {
        var endpointsOfTheArea = _api.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>()
            .Where(endpoint => IsInside(areaPath, endpoint))
            .ToList();

        var endpointsWithoutThePolicy = endpointsOfTheArea
            .Where(endpoint => !Requires(policy, endpoint))
            .Select(endpoint => endpoint.DisplayName);

        endpointsOfTheArea.ShouldNotBeEmpty();
        endpointsWithoutThePolicy.ShouldBeEmpty();
    }

    private static bool IsInside(string areaPath, RouteEndpoint endpoint) =>
        $"/{endpoint.RoutePattern.RawText?.TrimStart('/')}".StartsWith(areaPath, StringComparison.OrdinalIgnoreCase);

    private static bool Requires(string policy, Endpoint endpoint)
    {
        var isPublic = endpoint.Metadata.GetMetadata<IAllowAnonymous>() is not null;
        var requiredPolicies = endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>().Select(rule => rule.Policy);
        return !isPublic && requiredPolicies.Contains(policy);
    }

    private async Task<bool> IsAllowedAsync(Guid authUserId, string policy)
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var authorization = scope.ServiceProvider.GetRequiredService<IAuthorizationService>();
        var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", authUserId.ToString())], authenticationType: "Test"));

        var result = await authorization.AuthorizeAsync(user, policy);
        return result.Succeeded;
    }
}
