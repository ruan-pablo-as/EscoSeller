using System.Security.Claims;
using EscoSeller.WebApi.Authorization;
using EscoSeller.WebApi.IntegrationTests.Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace EscoSeller.WebApi.IntegrationTests.Api;

/// <summary>
/// Who passes the AdminOnly and CustomerOnly policies, read from the database (docs/05). The admin endpoints arrive
/// in the next phases, so the policies are checked here directly.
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

    private async Task<bool> IsAllowedAsync(Guid authUserId, string policy)
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var authorization = scope.ServiceProvider.GetRequiredService<IAuthorizationService>();
        var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", authUserId.ToString())], authenticationType: "Test"));

        var result = await authorization.AuthorizeAsync(user, policy);
        return result.Succeeded;
    }
}
