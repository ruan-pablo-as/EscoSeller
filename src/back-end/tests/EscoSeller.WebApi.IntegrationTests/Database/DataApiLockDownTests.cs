using Npgsql;

namespace EscoSeller.WebApi.IntegrationTests.Database;

/// <summary>
/// The Supabase Data API roles (anon, authenticated, service_role) must not reach anything: the API talks to the
/// database directly (docs/04, docs/07). The stub gives these roles Supabase's default grants, which the migrations take away.
/// </summary>
[Collection(nameof(DatabaseTestsGroup))]
public sealed class DataApiLockDownTests(DatabaseFixture database)
{
    private static readonly string[] DataApiRoles = ["anon", "authenticated", "service_role"];

    [Fact]
    public async Task DataApiRoles_HaveNoPrivilegeOnPublicTables()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();

        var grants = await scope.CountRowsAsync(
            """
            select public_table.tablename, data_api_role.name
              from pg_tables as public_table
             cross join unnest(@roles) as data_api_role(name)
             where public_table.schemaname = 'public'
               and has_table_privilege(
                       data_api_role.name,
                       format('%I.%I', public_table.schemaname, public_table.tablename),
                       'select,insert,update,delete,truncate,references,trigger')
            """,
            Roles());

        grants.ShouldBe(0);
    }

    [Fact]
    public async Task DataApiRoles_HaveNoPrivilegeOnPublicSequences()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();

        var grants = await scope.CountRowsAsync(
            """
            select public_sequence.relname, data_api_role.name
              from pg_class as public_sequence
             cross join unnest(@roles) as data_api_role(name)
             where public_sequence.relkind = 'S'
               and public_sequence.relnamespace = 'public'::regnamespace
               and has_sequence_privilege(data_api_role.name, public_sequence.oid, 'usage,select,update')
            """,
            Roles());

        grants.ShouldBe(0);
    }

    [Fact]
    public async Task DataApiRoles_CannotRunFunctionsOfThePublicOrPrivateSchemas()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();

        var grants = await scope.CountRowsAsync(
            """
            select routine.proname, data_api_role.name
              from pg_proc as routine
             cross join unnest(@roles) as data_api_role(name)
             where routine.pronamespace in ('public'::regnamespace, 'private'::regnamespace)
               and has_function_privilege(data_api_role.name, routine.oid, 'execute')
            """,
            Roles());

        grants.ShouldBe(0);
    }

    [Fact]
    public async Task DataApiRoles_CannotUseThePrivateSchema()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();

        var rolesWithAccess = await scope.CountRowsAsync(
            """
            select data_api_role.name
              from unnest(@roles) as data_api_role(name)
             where has_schema_privilege(data_api_role.name, 'private', 'create,usage')
            """,
            Roles());

        rolesWithAccess.ShouldBe(0);
    }

    [Fact]
    public async Task FutureObjectsInPublic_AreNotGrantedToDataApiRoles()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();

        var defaultGrants = await scope.CountRowsAsync(
            """
            select default_acl.defaclobjtype, grant_info.grantee
              from pg_default_acl as default_acl
             cross join lateral aclexplode(default_acl.defaclacl) as grant_info
             where default_acl.defaclnamespace = 'public'::regnamespace
               and grant_info.grantee in (select oid from pg_roles where rolname = any(@roles))
            """,
            Roles());

        defaultGrants.ShouldBe(0);
    }

    private static NpgsqlParameter Roles() => new("roles", DataApiRoles);
}
