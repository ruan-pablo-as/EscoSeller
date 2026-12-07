using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EscoSeller.Application.Customers;
using EscoSeller.WebApi.IntegrationTests.Database;
using Npgsql;

namespace EscoSeller.WebApi.IntegrationTests.Api;

/// <summary>"Minha conta": the customer reads and edits only their own data (CLI-02, docs/07).</summary>
[Collection(nameof(DatabaseTestsGroup))]
public sealed class ProfileEndpointsTests(DatabaseFixture database) : IAsyncDisposable
{
    private static readonly Uri ProfileUrl = new("/api/me/profile", UriKind.Relative);
    private readonly ApiFactory _api = new(database);

    public async ValueTask DisposeAsync() => await _api.DisposeAsync();

    [Fact]
    public async Task GetProfile_OfNewCustomer_ReturnsTheSignUpData()
    {
        var login = await TestLogins.CreateConfirmedAsync(database, "Bruno Teste", "(41) 98888-2222");

        var profile = await GetProfileAsync(login);

        profile.ShouldBe(new MyProfile("Bruno Teste", $"{login:N}@example.test", "5541988882222", IsOwner: false, IsAwaitingLinkReview: false));
    }

    [Fact]
    public async Task GetProfile_OfTheOwner_SaysIsOwner_D64()
    {
        var login = await TestLogins.CreateConfirmedAsync(database, "Dono Teste", "41 97777-3333");
        await using var owner = await TestLogins.MakeOwnerAsync(database, login);

        var profile = await GetProfileAsync(login);

        profile.IsOwner.ShouldBeTrue();
    }

    [Fact]
    public async Task GetProfile_OfLoginWithoutCustomer_Returns403()
    {
        using var client = ClientOf(Guid.NewGuid());

        using var response = await client.GetAsync(ProfileUrl, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task UpdateProfile_SavesTheNameAndTheNormalizedPhone()
    {
        var login = await TestLogins.CreateConfirmedAsync(database, "Carla Teste", "41 96666-4444");
        using var client = ClientOf(login);

        using var response = await client.PutAsJsonAsync(
            ProfileUrl, new UpdateMyProfileRequest("  Carla Souza  ", "(11) 95555-0000"), TestContext.Current.CancellationToken);
        var savedProfile = await GetProfileAsync(login);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        savedProfile.FullName.ShouldBe("Carla Souza");
        savedProfile.Phone.ShouldBe("5511955550000");
    }

    [Fact]
    public async Task UpdateProfile_ChangesOnlyTheCustomerOfTheToken()
    {
        var customerA = await TestLogins.CreateConfirmedAsync(database, "Cliente A", "41 91111-0001");
        var customerB = await TestLogins.CreateConfirmedAsync(database, "Cliente B", "41 91111-0002");
        using var clientOfA = ClientOf(customerA);

        using var response = await clientOfA.PutAsJsonAsync(
            ProfileUrl, new UpdateMyProfileRequest("Nome novo de A", "41 91111-0009"), TestContext.Current.CancellationToken);
        var profileOfA = await GetProfileAsync(customerA);
        var profileOfB = await GetProfileAsync(customerB);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        profileOfA.FullName.ShouldBe("Nome novo de A");
        profileOfB.FullName.ShouldBe("Cliente B");
        profileOfB.Phone.ShouldBe("5541911110002");
    }

    [Fact]
    public async Task UpdateProfile_ToThePhoneOfAPreRegistration_WaitsForTheOwnerReview_RN22()
    {
        await PreRegisterCustomerAsync("Cliente do Balcão", "5541977770001");
        var login = await TestLogins.CreateConfirmedAsync(database, "Elisa Teste", "41 93333-7777");
        using var client = ClientOf(login);

        using var response = await client.PutAsJsonAsync(
            ProfileUrl, new UpdateMyProfileRequest("Elisa Teste", "(41) 97777-0001"), TestContext.Current.CancellationToken);
        var profile = await response.Content.ReadFromJsonAsync<MyProfile>(TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        profile.ShouldNotBeNull().IsAwaitingLinkReview.ShouldBeTrue();
    }

    [Fact]
    public async Task UpdateProfile_KeepingThePhone_DoesNotAskForReview()
    {
        var login = await TestLogins.CreateConfirmedAsync(database, "Fábio Teste", "41 93333-8888");
        using var client = ClientOf(login);

        using var response = await client.PutAsJsonAsync(
            ProfileUrl, new UpdateMyProfileRequest("Fábio Souza", "41 93333-8888"), TestContext.Current.CancellationToken);
        var profile = await response.Content.ReadFromJsonAsync<MyProfile>(TestContext.Current.CancellationToken);

        profile.ShouldNotBeNull().IsAwaitingLinkReview.ShouldBeFalse();
    }

    [Theory]
    [InlineData("", "41 99999-0000", "fullName")]
    [InlineData("Nome\u0007Estranho", "41 99999-0000", "fullName")]
    [InlineData("Davi Teste", "123", "phone")]
    [InlineData("Davi Teste", null, "phone")]
    public async Task UpdateProfile_WithInvalidData_Returns400ForTheField(string? fullName, string? phone, string invalidField)
    {
        var login = await TestLogins.CreateConfirmedAsync(database, "Davi Teste", "41 93333-5555");
        using var client = ClientOf(login);

        using var response = await client.PutAsJsonAsync(ProfileUrl, new UpdateMyProfileRequest(fullName, phone), TestContext.Current.CancellationToken);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblem>(TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.ShouldNotBeNull().Errors.Keys.ShouldBe([invalidField]);
    }

    /// <summary>A customer the owner registers by hand, only with name and phone, before the person has a login (RN-22).</summary>
    private Task PreRegisterCustomerAsync(string fullName, string phone) =>
        database.ExecuteAndCommitAsync(
            "insert into customers (full_name, phone) values (@fullName, @phone)",
            new NpgsqlParameter("fullName", fullName),
            new NpgsqlParameter("phone", phone));

    private async Task<MyProfile> GetProfileAsync(Guid login)
    {
        using var client = ClientOf(login);
        var profile = await client.GetFromJsonAsync<MyProfile>(ProfileUrl, TestContext.Current.CancellationToken);
        return profile.ShouldNotBeNull();
    }

    private HttpClient ClientOf(Guid login)
    {
        var client = _api.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.ValidFor(login));
        return client;
    }

    private sealed record ValidationProblem(Dictionary<string, string[]> Errors);
}
