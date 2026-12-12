using EscoSeller.Infra.Data.Migrations;
using Npgsql;

namespace EscoSeller.WebApi.IntegrationTests.Database;

/// <summary>
/// The API connects with its own database user, which can do only what the API needs (docs/04, docs/07).
/// "set local role" makes the rest of the test transaction run with that user's privileges.
/// </summary>
[Collection(nameof(DatabaseTestsGroup))]
public sealed class ApiDatabaseRoleTests(DatabaseFixture database)
{
    private const string ActAsApi = $"set local role {ApiDatabaseRole.RoleName}";

    [Fact]
    // The login is turned on by the owner in Supabase (docs/08) and by DatabaseFixture here, so it is not checked.
    public async Task ApiRole_HasNoSpecialPowers()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();

        var specialPowers = await scope.CountRowsAsync(
            """
            select rolname
              from pg_roles
             where rolname = @role
               and (rolsuper or rolbypassrls or rolcreaterole or rolcreatedb or rolreplication)
            """,
            Role());

        specialPowers.ShouldBe(0);
    }

    [Fact]
    public async Task ApiRole_ReadsAndWritesBusinessTables()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        await scope.ExecuteAsync(ActAsApi);

        await scope.ExecuteAsync("insert into customers (full_name, phone) values ('Cliente da API', '5541911112222')");
        await scope.ExecuteAsync("update customers set full_name = 'Cliente editado' where phone = '5541911112222'");
        var customers = await scope.QuerySingleAsync<long>("select count(*) from customers where full_name = 'Cliente editado'");
        await scope.ExecuteAsync("delete from customers where phone = '5541911112222'");

        customers.ShouldBe(1);
    }

    [Fact]
    public async Task ApiRole_UsesTheSequences()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        await scope.ExecuteAsync(ActAsApi);

        var nextCode = await scope.QuerySingleAsync<long>("select nextval('product_code_seq')");

        nextCode.ShouldBeGreaterThan(0);
    }

    [Fact]
    public async Task ApiRole_EditsTheStoreSettings()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        await scope.ExecuteAsync(ActAsApi);

        await scope.ExecuteAsync("update store_settings set contact_display_name = 'Loja de teste'");

        var name = await scope.QuerySingleAsync<string>("select contact_display_name from store_settings");
        name.ShouldBe("Loja de teste");
    }

    [Fact]
    public async Task ApiRole_CannotChooseTheOwner()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        await scope.ExecuteAsync(ActAsApi);

        var error = await Should.ThrowAsync<PostgresException>(() =>
            scope.ExecuteAsync("update store_settings set owner_user_id = null"));

        error.SqlState.ShouldBe(PostgresErrorCodes.InsufficientPrivilege);
    }

    [Theory]
    [InlineData("insert into store_settings (id) values (2)")]
    [InlineData("delete from store_settings")]
    [InlineData("select * from \"__EFMigrationsHistory\"")]
    [InlineData("select * from auth.users")]
    [InlineData("create table public.not_allowed (id int)")]
    public async Task ApiRole_CannotGoBeyondWhatTheApiNeeds(string sql)
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        await scope.ExecuteAsync(ActAsApi);

        var error = await Should.ThrowAsync<PostgresException>(() => scope.ExecuteAsync(sql));

        error.SqlState.ShouldBe(PostgresErrorCodes.InsufficientPrivilege);
    }

    [Fact]
    public async Task ApiRole_CannotRunThePrivateFunctions()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();

        var runnableFunctions = await scope.CountRowsAsync(
            """
            select routine.proname
              from pg_proc as routine
             where routine.pronamespace = 'private'::regnamespace
               and has_function_privilege(@role, routine.oid, 'execute')
            """,
            Role());

        runnableFunctions.ShouldBe(0);
    }

    // Guards future migrations: a new table without the grants and the policy would be out of the API's reach.
    // has_table_privilege is checked once per privilege, because with a list it answers "any of them".
    [Fact]
    public async Task EveryBusinessTable_IsFullyReachableByTheApi()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();

        var unreachableTables = await scope.QueryAsync(
            """
            select public_table.tablename
              from pg_tables as public_table
             where public_table.schemaname = 'public'
               and public_table.tablename not in ('__EFMigrationsHistory', 'store_settings')
               and (not has_table_privilege(@role, format('public.%I', public_table.tablename), 'select')
                    or not has_table_privilege(@role, format('public.%I', public_table.tablename), 'insert')
                    or not has_table_privilege(@role, format('public.%I', public_table.tablename), 'update')
                    or not has_table_privilege(@role, format('public.%I', public_table.tablename), 'delete')
                    or not exists (select 1
                                     from pg_policies as policy
                                    where policy.schemaname = 'public'
                                      and policy.tablename = public_table.tablename
                                      and @role = any(policy.roles)))
            """,
            reader => reader.GetString(0),
            Role());

        unreachableTables.ShouldBeEmpty();
    }

    [Fact]
    public async Task EverySequence_IsUsableByTheApi()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();

        var unusableSequences = await scope.QueryAsync(
            """
            select sequence.sequencename
              from pg_sequences as sequence
             where sequence.schemaname = 'public'
               and not has_sequence_privilege(@role, format('public.%I', sequence.sequencename), 'usage')
            """,
            reader => reader.GetString(0),
            Role());

        unusableSequences.ShouldBeEmpty();
    }

    [Fact]
    public async Task Policies_ExistOnlyForTheApi()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();

        var otherPolicies = await scope.QueryAsync(
            """
            select policy.tablename || ': ' || array_to_string(policy.roles, ', ')
              from pg_policies as policy
             where policy.schemaname = 'public'
               and policy.roles <> array[@role]::name[]
            """,
            reader => reader.GetString(0),
            Role());

        otherPolicies.ShouldBeEmpty();
    }

    private static NpgsqlParameter Role() => new("role", ApiDatabaseRole.RoleName);
}
