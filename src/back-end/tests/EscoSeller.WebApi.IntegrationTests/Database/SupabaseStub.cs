namespace EscoSeller.WebApi.IntegrationTests.Database;

/// <summary>
/// The pieces of a Supabase database that our migrations depend on, recreated on a plain PostgreSQL container:
/// the auth.users table (only the columns our triggers read) and the Data API roles with Supabase's default grants,
/// which the migrations must take away.
/// </summary>
internal static class SupabaseStub
{
    public const string Sql = """
        create schema auth;

        create table auth.users (
            id uuid primary key,
            email text,
            email_confirmed_at timestamptz,
            raw_user_meta_data jsonb not null default '{}'
        );

        create role anon nologin;
        create role authenticated nologin;
        create role service_role nologin;
        grant usage on schema public to anon, authenticated, service_role;
        alter default privileges in schema public grant all on tables to anon, authenticated, service_role;
        alter default privileges in schema public grant all on sequences to anon, authenticated, service_role;
        alter default privileges in schema public grant all on routines to anon, authenticated, service_role;
        """;
}
