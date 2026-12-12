using Npgsql;
using NpgsqlTypes;

namespace EscoSeller.WebApi.IntegrationTests.Database;

/// <summary>The triggers on auth.users that create or link a customer when a login is confirmed (RN-22, docs/04).</summary>
[Collection(nameof(DatabaseTestsGroup))]
public sealed class CustomerLoginTriggerTests(DatabaseFixture database)
{
    private const string SelectCustomers =
        "select id, auth_user_id, full_name, email, phone, balance, awaiting_link_review from customers";

    [Fact]
    public async Task ConfirmedSignUp_CreatesCustomerWithNameAndZeroBalance()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var signUp = new SignUpData("ana@example.com", FullName: "Ana Teste");

        await SignUpAsync(scope, signUp);

        var customer = await FindCustomerOfLoginAsync(scope, signUp.UserId);
        customer.ShouldNotBeNull();
        customer.FullName.ShouldBe("Ana Teste");
        customer.Email.ShouldBe("ana@example.com");
        customer.Balance.ShouldBe(0m);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task ConfirmedSignUp_WithoutName_UsesTheEmailBeforeTheAt(string? typedName)
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var signUp = new SignUpData("helena.teste@example.com", FullName: typedName);

        await SignUpAsync(scope, signUp);

        var customer = await FindCustomerOfLoginAsync(scope, signUp.UserId);
        customer.ShouldNotBeNull();
        customer.FullName.ShouldBe("helena.teste");
    }

    [Fact]
    public async Task ConfirmedSignUp_RemovesControlCharactersFromTheName()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var signUp = new SignUpData("igor@example.com", FullName: "\tIgor\u0007 Teste \r\n");

        await SignUpAsync(scope, signUp);

        var customer = await FindCustomerOfLoginAsync(scope, signUp.UserId);
        customer.ShouldNotBeNull();
        customer.FullName.ShouldBe("Igor Teste");
    }

    [Fact]
    public async Task ConfirmedSignUp_CutsTheNameAt120Characters()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var signUp = new SignUpData("julia@example.com", FullName: new string('J', 500));

        await SignUpAsync(scope, signUp);

        var customer = await FindCustomerOfLoginAsync(scope, signUp.UserId);
        customer.ShouldNotBeNull();
        customer.FullName.Length.ShouldBe(120);
    }

    [Theory]
    [InlineData("+55 (41) 90000-0001", "5541900000001")]
    [InlineData("(41) 90000-0001", "5541900000001")]
    [InlineData("41 3000-0000", "554130000000")]
    [InlineData("(041) 90000-0001", "5541900000001")]
    [InlineData("0055 41 90000-0001", "5541900000001")]
    public async Task ConfirmedSignUp_StoresPhoneAsDigitsWithCountryCode(string typedPhone, string storedPhone)
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var signUp = new SignUpData("elis@example.com", FullName: "Elis Teste", Phone: typedPhone);

        await SignUpAsync(scope, signUp);

        var customer = await FindCustomerOfLoginAsync(scope, signUp.UserId);
        customer.ShouldNotBeNull();
        customer.Phone.ShouldBe(storedPhone);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("9000-0001")]
    [InlineData("+55 41 90000-0001 ramal 22")]
    [InlineData("+44 1234 567890")]
    public async Task ConfirmedSignUp_WithInvalidPhone_StoresNoPhone(string typedPhone)
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var signUp = new SignUpData("fabio@example.com", FullName: "Fábio Teste", Phone: typedPhone);

        await SignUpAsync(scope, signUp);

        var customer = await FindCustomerOfLoginAsync(scope, signUp.UserId);
        customer.ShouldNotBeNull();
        customer.Phone.ShouldBeNull();
    }

    [Fact]
    public async Task SignUp_CreatesCustomerOnlyAfterTheEmailIsConfirmed()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var signUp = new SignUpData("bia@example.com", FullName: "Bia Teste", EmailConfirmed: false);

        await SignUpAsync(scope, signUp);
        var customerBeforeConfirmation = await FindCustomerOfLoginAsync(scope, signUp.UserId);
        await ConfirmEmailAsync(scope, signUp.UserId);
        var customerAfterConfirmation = await FindCustomerOfLoginAsync(scope, signUp.UserId);

        customerBeforeConfirmation.ShouldBeNull();
        customerAfterConfirmation.ShouldNotBeNull();
    }

    [Fact]
    public async Task ConfirmingAgain_DoesNotCreateAnotherCustomer()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var signUp = new SignUpData("ivo@example.com", FullName: "Ivo Teste");
        await SignUpAsync(scope, signUp);
        var customersBefore = await CountAllCustomersAsync(scope);

        await ConfirmEmailAsync(scope, signUp.UserId);
        await scope.ExecuteAsync("update auth.users set email_confirmed_at = null where id = @userId", UserId(signUp.UserId));
        await ConfirmEmailAsync(scope, signUp.UserId);

        var customersAfter = await CountAllCustomersAsync(scope);
        customersAfter.ShouldBe(customersBefore);
    }

    [Fact]
    public async Task SignUpWithoutEmail_IsNotBlockedAndCreatesNoCustomer()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var signUp = new SignUpData(Email: null, FullName: "Sem E-mail");

        await SignUpAsync(scope, signUp);

        var customer = await FindCustomerOfLoginAsync(scope, signUp.UserId);
        customer.ShouldBeNull();
    }

    [Fact]
    public async Task ConfirmedSignUp_WithThePhoneOfAPreRegistration_WaitsForTheOwnerReview_RN22()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var preRegistrationId = await PreRegisterCustomerAsync(scope, "Bruno do Corredor", "5541900000002");
        var signUp = new SignUpData("bruno@example.com", FullName: "Bruno Silva", Phone: "41 90000-0002");

        await SignUpAsync(scope, signUp);

        var newCustomer = await FindCustomerOfLoginAsync(scope, signUp.UserId);
        var preRegistration = await GetCustomerAsync(scope, preRegistrationId);
        newCustomer.ShouldNotBeNull();
        newCustomer.Id.ShouldNotBe(preRegistrationId);
        newCustomer.IsAwaitingLinkReview.ShouldBeTrue();
        preRegistration.AuthUserId.ShouldBeNull();
    }

    [Fact]
    public async Task ConfirmedSignUp_WithAnotherPhone_DoesNotWaitForReview_RN22()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        await PreRegisterCustomerAsync(scope, "Carla do RH", "5541900000003");
        var signUp = new SignUpData("gabi@example.com", FullName: "Gabi", Phone: "41 90000-0009");

        await SignUpAsync(scope, signUp);

        var customer = await FindCustomerOfLoginAsync(scope, signUp.UserId);
        customer.ShouldNotBeNull();
        customer.IsAwaitingLinkReview.ShouldBeFalse();
    }

    [Fact]
    public async Task ConfirmedSignUp_WithThePhoneOfACustomerWhoAlreadyHasALogin_DoesNotWaitForReview_RN22()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        await SignUpAsync(scope, new SignUpData("hugo@example.com", FullName: "Hugo", Phone: "41 90000-0004"));
        var signUp = new SignUpData("hugo.outro@example.com", FullName: "Hugo de novo", Phone: "41 90000-0004");

        await SignUpAsync(scope, signUp);

        var customer = await FindCustomerOfLoginAsync(scope, signUp.UserId);
        customer.ShouldNotBeNull();
        customer.IsAwaitingLinkReview.ShouldBeFalse();
    }

    [Fact]
    public async Task ConfirmedSignUp_WithThePhoneOfAnAnonymizedCustomer_DoesNotWaitForReview_RN19()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var anonymizedCustomerId = await PreRegisterCustomerAsync(scope, "Cliente anonimizado", "5541900000005");
        await scope.ExecuteAsync(
            "update customers set anonymized_at = now() where id = @customerId",
            new NpgsqlParameter("customerId", anonymizedCustomerId));
        var signUp = new SignUpData("pessoa.nova@example.com", FullName: "Pessoa Nova", Phone: "41 90000-0005");

        await SignUpAsync(scope, signUp);

        var customer = await FindCustomerOfLoginAsync(scope, signUp.UserId);
        customer.ShouldNotBeNull();
        customer.IsAwaitingLinkReview.ShouldBeFalse();
    }

    [Fact]
    public async Task ConfirmedSignUp_WithoutPhone_DoesNotWaitForReview_RN22()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        await PreRegisterCustomerAsync(scope, "Cliente sem telefone igual", "5541900000006");
        var signUp = new SignUpData("rui@example.com", FullName: "Rui", Phone: null);

        await SignUpAsync(scope, signUp);

        var customer = await FindCustomerOfLoginAsync(scope, signUp.UserId);
        customer.ShouldNotBeNull();
        customer.IsAwaitingLinkReview.ShouldBeFalse();
    }

    [Fact]
    public async Task ConfirmedSignUp_WithEmailOfACustomerLinkedToAnotherLogin_CreatesCustomerWithoutEmail()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var firstSignUp = new SignUpData("leo@example.com", FullName: "Leo");
        await SignUpAsync(scope, firstSignUp);
        await scope.ExecuteAsync(
            "update customers set email = 'mia@example.com' where auth_user_id = @userId", UserId(firstSignUp.UserId));
        var secondSignUp = new SignUpData("mia@example.com", FullName: "Mia");

        await SignUpAsync(scope, secondSignUp);

        var secondCustomer = await FindCustomerOfLoginAsync(scope, secondSignUp.UserId);
        secondCustomer.ShouldNotBeNull();
        secondCustomer.Email.ShouldBeNull();
    }

    [Fact]
    public async Task SignUp_IsNotBlockedWhenCreatingTheCustomerFails_D58()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        await scope.ExecuteAsync(
            "alter table customers add constraint ck_customers_simulated_failure check (full_name <> 'Falha Simulada')");
        var signUp = new SignUpData("nina@example.com", FullName: "Falha Simulada");

        await SignUpAsync(scope, signUp);

        var logins = await scope.QuerySingleAsync<long>("select count(*) from auth.users where id = @userId", UserId(signUp.UserId));
        var customer = await FindCustomerOfLoginAsync(scope, signUp.UserId);
        logins.ShouldBe(1);
        customer.ShouldBeNull();
    }

    [Fact]
    public async Task LoginEmailChange_UpdatesTheCustomerEmail()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var signUp = new SignUpData("davi@example.com", FullName: "Davi");
        await SignUpAsync(scope, signUp);

        await ChangeLoginEmailAsync(scope, signUp.UserId, "davi.novo@example.com");

        var customer = await FindCustomerOfLoginAsync(scope, signUp.UserId);
        customer.ShouldNotBeNull();
        customer.Email.ShouldBe("davi.novo@example.com");
    }

    [Fact]
    public async Task LoginEmailChange_ToTheEmailOfAnotherCustomer_IsNotBlocked()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var otherSignUp = new SignUpData("outra@example.com", FullName: "Outra Pessoa");
        await SignUpAsync(scope, otherSignUp);
        await scope.ExecuteAsync(
            "update customers set email = 'ocupado@example.com' where auth_user_id = @userId", UserId(otherSignUp.UserId));
        var signUp = new SignUpData("edu@example.com", FullName: "Edu");
        await SignUpAsync(scope, signUp);

        await ChangeLoginEmailAsync(scope, signUp.UserId, "ocupado@example.com");

        var customer = await FindCustomerOfLoginAsync(scope, signUp.UserId);
        customer.ShouldNotBeNull();
        customer.Email.ShouldBe("edu@example.com");
    }

    [Fact]
    public async Task TriggerFunctions_RunAsTheirOwnerWithAnEmptySearchPath()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();

        var triggerFunctions = await scope.QuerySingleAsync<long>(
            "select count(*) from pg_proc where pronamespace = 'private'::regnamespace");
        var unsafeTriggerFunctions = await scope.CountRowsAsync(
            """
            select proname
              from pg_proc
             where pronamespace = 'private'::regnamespace
               and not (prosecdef and 'search_path=""' = any(coalesce(proconfig, '{}')))
            """);

        triggerFunctions.ShouldBe(2);
        unsafeTriggerFunctions.ShouldBe(0);
    }

    /// <summary>What the person fills in on the sign-up form, and whether the confirmation e-mail was already clicked.</summary>
    private sealed record SignUpData(string? Email, string? FullName = null, string? Phone = null, bool EmailConfirmed = true)
    {
        public Guid UserId { get; } = Guid.NewGuid();
    }

    private sealed record CustomerRow(
        Guid Id, Guid? AuthUserId, string FullName, string? Email, string? Phone, decimal Balance, bool IsAwaitingLinkReview);

    private static Task SignUpAsync(TestDatabaseScope scope, SignUpData signUp) =>
        scope.ExecuteAsync(
            """
            insert into auth.users (id, email, email_confirmed_at, raw_user_meta_data)
            values (
                @userId,
                @email,
                case when @emailConfirmed then now() end,
                jsonb_build_object('full_name', @fullName, 'phone', @phone))
            """,
            UserId(signUp.UserId),
            TextOrNull("email", signUp.Email),
            new NpgsqlParameter("emailConfirmed", signUp.EmailConfirmed),
            TextOrNull("fullName", signUp.FullName),
            TextOrNull("phone", signUp.Phone));

    private static Task ConfirmEmailAsync(TestDatabaseScope scope, Guid userId) =>
        scope.ExecuteAsync("update auth.users set email_confirmed_at = now() where id = @userId", UserId(userId));

    private static Task ChangeLoginEmailAsync(TestDatabaseScope scope, Guid userId, string newEmail) =>
        scope.ExecuteAsync(
            "update auth.users set email = @newEmail where id = @userId",
            UserId(userId),
            new NpgsqlParameter("newEmail", newEmail));

    /// <summary>A customer the owner registers by hand, only with name and phone, before the person has a login (RN-22).</summary>
    private static Task<Guid> PreRegisterCustomerAsync(TestDatabaseScope scope, string fullName, string phone) =>
        scope.QuerySingleAsync<Guid>(
            "insert into customers (full_name, phone) values (@fullName, @phone) returning id",
            new NpgsqlParameter("fullName", fullName),
            new NpgsqlParameter("phone", phone));

    private static async Task<CustomerRow?> FindCustomerOfLoginAsync(TestDatabaseScope scope, Guid userId)
    {
        var customers = await scope.QueryAsync($"{SelectCustomers} where auth_user_id = @userId", ReadCustomer, UserId(userId));
        return customers.SingleOrDefault();
    }

    private static async Task<CustomerRow> GetCustomerAsync(TestDatabaseScope scope, Guid customerId)
    {
        var customers = await scope.QueryAsync(
            $"{SelectCustomers} where id = @customerId", ReadCustomer, new NpgsqlParameter("customerId", customerId));
        return customers.Single();
    }

    private static Task<long> CountAllCustomersAsync(TestDatabaseScope scope) =>
        scope.QuerySingleAsync<long>("select count(*) from customers");

    private static CustomerRow ReadCustomer(NpgsqlDataReader row) => new(
        Id: row.GetGuid(0),
        AuthUserId: row.IsDBNull(1) ? null : row.GetGuid(1),
        FullName: row.GetString(2),
        Email: row.IsDBNull(3) ? null : row.GetString(3),
        Phone: row.IsDBNull(4) ? null : row.GetString(4),
        Balance: row.GetDecimal(5),
        IsAwaitingLinkReview: row.GetBoolean(6));

    private static NpgsqlParameter UserId(Guid userId) => new("userId", userId);

    private static NpgsqlParameter TextOrNull(string name, string? value) =>
        new(name, NpgsqlDbType.Text) { Value = (object?)value ?? DBNull.Value };
}
