using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EscoSeller.Infra.Data.Migrations;

/// <summary>Products start as a draft, hidden from the customers until the owner publishes them (RN-01, D-78).</summary>
public partial class DraftProductStatus : Migration
{
    private const string ConstraintName = "ck_products_status";
    private const string ProductsTable = "products";

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(ConstraintName, ProductsTable);
        migrationBuilder.AddCheckConstraint(
            ConstraintName, ProductsTable, "status in ('draft', 'active', 'inactive', 'discontinued')");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // The other hidden status: going back must never show a draft to the customers.
        migrationBuilder.Sql("update public.products set status = 'discontinued' where status = 'draft';");

        migrationBuilder.DropCheckConstraint(ConstraintName, ProductsTable);
        migrationBuilder.AddCheckConstraint(
            ConstraintName, ProductsTable, "status in ('active', 'inactive', 'discontinued')");
    }
}
