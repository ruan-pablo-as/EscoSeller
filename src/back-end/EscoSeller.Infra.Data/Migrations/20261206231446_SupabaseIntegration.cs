using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EscoSeller.Infra.Data.Migrations;

/// <summary>
/// What EF Core cannot model: links to Supabase Auth (auth.users), the triggers that create a customer when a
/// login is confirmed and keep its e-mail in sync (RN-22), case-insensitive unique e-mail, the single settings row and the lock-down of
/// the public Data API (RLS on with no policies plus revoked privileges, docs/04 and docs/07).
/// </summary>
public partial class SupabaseIntegration : Migration
{
    private static readonly string[] PublicTables =
    [
        "customers", "products", "product_images", "stock_movements", "orders", "order_items",
        "payments", "credits", "payment_receipts", "store_settings", "\"__EFMigrationsHistory\"",
    ];

    private const string UniqueCustomerEmail = """
        create unique index ix_customers_email_lower on public.customers (lower(email)) where email is not null;
        """;

    private const string ForeignKeysToSupabaseAuth = """
        alter table public.customers
            add constraint fk_customers_auth_users_auth_user_id
            foreign key (auth_user_id) references auth.users (id) on delete set null;

        alter table public.store_settings
            add constraint fk_store_settings_auth_users_owner_user_id
            foreign key (owner_user_id) references auth.users (id) on delete set null;
        """;

    private const string SingleSettingsRow = """
        insert into public.store_settings (id) values (1) on conflict (id) do nothing;
        """;

    // Internal functions live outside the "public" schema, which Supabase exposes through its Data API.
    private const string PrivateSchema = "create schema if not exists private;";

    // D-58: a trigger error would undo the sign-up or the confirmation in Supabase, so failures only raise a warning.
    // The login is then left without a customer (the API denies access) and the owner fixes it (ADM-22).
    // Only the error code is logged: the message could contain the e-mail.
    private const string CreateCustomerOnConfirmedLogin = """
        create function private.create_customer_for_auth_user()
        returns trigger
        language plpgsql
        security definer
        set search_path = ''
        as $$
        declare
            max_name_length constant integer := 120;
            customer_name text;
            phone_digits text;
            email_belongs_to_another_customer boolean;
            phone_matches_a_pre_registration boolean;
        begin
            if new.email is null or new.email_confirmed_at is null then
                return new;
            end if;

            if tg_op = 'UPDATE' and old.email_confirmed_at is not null then
                return new;
            end if;

            if exists (select 1 from public.customers where auth_user_id = new.id) then
                return new;
            end if;

            begin
                -- full_name and phone are typed by the person at sign-up: never trust them as they come.
                customer_name := nullif(
                    left(trim(regexp_replace(new.raw_user_meta_data ->> 'full_name', '[[:cntrl:]]', '', 'g')), max_name_length),
                    '');
                customer_name := coalesce(
                    customer_name,
                    nullif(left(split_part(new.email, '@', 1), max_name_length), ''),
                    'Cliente');

                -- Stored with the country code (wa.me links need it): area code + number = 10 or 11 digits.
                phone_digits := regexp_replace(new.raw_user_meta_data ->> 'phone', '\D', '', 'g');
                if length(phone_digits) in (10, 11) then
                    phone_digits := '55' || phone_digits;
                end if;
                if length(phone_digits) not between 12 and 13 then
                    phone_digits := null;
                end if;

                -- RN-22: a login is never linked by itself, because the typed phone is not verified. When the phone
                -- matches a customer registered by the owner, the new customer waits for the owner to link them or to
                -- say they are different people (ADM-22). An anonymized customer (RN-19) is never a match.
                phone_matches_a_pre_registration := phone_digits is not null and exists (
                    select 1 from public.customers
                     where auth_user_id is null
                       and anonymized_at is null
                       and phone = phone_digits);

                -- Another customer already uses this e-mail: create the customer without it.
                email_belongs_to_another_customer := exists (
                    select 1 from public.customers where lower(email) = lower(new.email));

                insert into public.customers (auth_user_id, full_name, email, phone, awaiting_link_review)
                values (
                    new.id,
                    customer_name,
                    case when email_belongs_to_another_customer then null else new.email end,
                    phone_digits,
                    phone_matches_a_pre_registration);
            exception
                when others then
                    raise warning 'customer creation failed for auth user % (sqlstate %)', new.id, sqlstate;
            end;

            return new;
        end;
        $$;

        create trigger customers_create_on_confirmed_login
        after insert or update of email_confirmed_at on auth.users
        for each row
        execute function private.create_customer_for_auth_user();
        """;

    private const string SyncCustomerEmailOnLoginEmailChange = """
        create function private.sync_customer_email_from_auth_user()
        returns trigger
        language plpgsql
        security definer
        set search_path = ''
        as $$
        begin
            begin
                -- Skipped when another customer already uses the new e-mail: the owner sorts it out (ADM-22).
                update public.customers as customer
                   set email = new.email,
                       updated_at = now()
                 where customer.auth_user_id = new.id
                   and not exists (
                       select 1 from public.customers as other
                        where lower(other.email) = lower(new.email)
                          and other.id <> customer.id);
            exception
                when others then
                    raise warning 'customer e-mail sync failed for auth user % (sqlstate %)', new.id, sqlstate;
            end;

            return new;
        end;
        $$;

        create trigger customers_sync_email_on_login_email_change
        after update of email on auth.users
        for each row
        when (old.email is distinct from new.email and new.email_confirmed_at is not null)
        execute function private.sync_customer_email_from_auth_user();
        """;

    // The API reaches the database directly, so no Supabase Data API role needs anything in "public" or "private".
    // These roles exist only in Supabase; the check keeps the migration runnable on plain PostgreSQL (tests).
    private const string LockDownPublicDataApi = """
        do $$
        declare
            data_api_role text;
        begin
            -- PostgreSQL lets everyone (PUBLIC) run a new function unless told otherwise.
            revoke all on all routines in schema private from public;

            foreach data_api_role in array array['anon', 'authenticated', 'service_role'] loop
                if exists (select 1 from pg_roles where rolname = data_api_role) then
                    execute format('revoke all on all tables in schema public from %I', data_api_role);
                    execute format('revoke all on all sequences in schema public from %I', data_api_role);
                    execute format('revoke all on all routines in schema public from %I', data_api_role);
                    execute format('alter default privileges in schema public revoke all on tables from %I', data_api_role);
                    execute format('alter default privileges in schema public revoke all on sequences from %I', data_api_role);
                    execute format('alter default privileges in schema public revoke all on routines from %I', data_api_role);
                    execute format('revoke all on all routines in schema private from %I', data_api_role);
                    execute format('revoke all on schema private from %I', data_api_role);
                end if;
            end loop;
        end
        $$;
        """;

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(UniqueCustomerEmail);
        migrationBuilder.Sql(ForeignKeysToSupabaseAuth);
        migrationBuilder.Sql(SingleSettingsRow);
        migrationBuilder.Sql(PrivateSchema);
        migrationBuilder.Sql(CreateCustomerOnConfirmedLogin);
        migrationBuilder.Sql(SyncCustomerEmailOnLoginEmailChange);

        foreach (var table in PublicTables)
        {
            migrationBuilder.Sql($"alter table public.{table} enable row level security;");
        }

        migrationBuilder.Sql(LockDownPublicDataApi);
    }

    // Row level security, the revoked privileges and the settings row are kept on purpose: going back must never
    // open the Data API or erase the store settings. Dropping the tables is the job of the InitialSchema rollback.
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("drop trigger if exists customers_sync_email_on_login_email_change on auth.users;");
        migrationBuilder.Sql("drop trigger if exists customers_create_on_confirmed_login on auth.users;");
        migrationBuilder.Sql("drop function if exists private.sync_customer_email_from_auth_user();");
        migrationBuilder.Sql("drop function if exists private.create_customer_for_auth_user();");
        migrationBuilder.Sql("drop schema if exists private;");
        migrationBuilder.Sql("alter table public.store_settings drop constraint if exists fk_store_settings_auth_users_owner_user_id;");
        migrationBuilder.Sql("alter table public.customers drop constraint if exists fk_customers_auth_users_auth_user_id;");
        migrationBuilder.Sql("drop index if exists public.ix_customers_email_lower;");
    }
}
