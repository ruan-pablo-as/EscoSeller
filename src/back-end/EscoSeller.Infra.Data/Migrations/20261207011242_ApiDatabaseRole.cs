using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EscoSeller.Infra.Data.Migrations;

/// <summary>
/// The database user of the API (docs/04, docs/07): it reads and writes only the business tables, through row level
/// security policies that exist for it alone, so the Data API roles stay locked out. It cannot change who the owner
/// is (store_settings.owner_user_id), touch the migrations history, the auth schema or the private functions.
/// The role is created without login: the owner sets its password in the Supabase SQL Editor (docs/08), so no
/// password ever reaches the repository.
/// </summary>
public partial class ApiDatabaseRole : Migration
{
    public const string RoleName = "escoseller_api";

    private const string PolicyName = "api_full_access";

    private static readonly string[] BusinessTables =
    [
        "customers", "products", "product_images", "stock_movements", "orders", "order_items",
        "payments", "credits", "payment_receipts",
    ];

    // Every store_settings column except id and owner_user_id: the owner is set only by hand, in SQL (docs/07).
    private static readonly string[] EditableSettingsColumns =
    [
        "pix_key", "pix_merchant_name", "pix_merchant_city", "pix_holder_name", "whatsapp_phone",
        "contact_display_name", "admin_notification_email", "restricted_weekdays", "updated_at",
    ];

    // Roles belong to the whole PostgreSQL server, so the migration must not fail if the role already exists.
    private const string CreateRole = $$"""
        do $$
        begin
            if not exists (select 1 from pg_roles where rolname = '{{RoleName}}') then
                create role {{RoleName}} nologin;
            end if;
        end
        $$;
        """;

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(CreateRole);
        migrationBuilder.Sql($"grant usage on schema public to {RoleName};");

        foreach (var table in BusinessTables)
        {
            migrationBuilder.Sql($"grant select, insert, update, delete on public.{table} to {RoleName};");
            migrationBuilder.Sql(CreatePolicyFor(table));
        }

        migrationBuilder.Sql($"grant select on public.store_settings to {RoleName};");
        migrationBuilder.Sql($"grant update ({string.Join(", ", EditableSettingsColumns)}) on public.store_settings to {RoleName};");
        migrationBuilder.Sql(CreatePolicyFor("store_settings"));

        migrationBuilder.Sql($"grant usage, select on all sequences in schema public to {RoleName};");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        foreach (var table in BusinessTables.Append("store_settings"))
        {
            migrationBuilder.Sql($"drop policy if exists {PolicyName} on public.{table};");
        }

        migrationBuilder.Sql($$"""
            do $$
            begin
                if exists (select 1 from pg_roles where rolname = '{{RoleName}}') then
                    drop owned by {{RoleName}};
                    drop role {{RoleName}};
                end if;
            end
            $$;
            """);
    }

    // Row level security is on for every table (SupabaseIntegration); without a policy the API would see no rows.
    private static string CreatePolicyFor(string table) =>
        $"create policy {PolicyName} on public.{table} for all to {RoleName} using (true) with check (true);";
}
