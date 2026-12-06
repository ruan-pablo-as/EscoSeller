using System.Globalization;
using Npgsql;

namespace EscoSeller.WebApi.IntegrationTests.Database;

[Collection(nameof(DatabaseTestsGroup))]
public sealed class SchemaTests(DatabaseFixture database)
{
    private static readonly string[] ExpectedTables =
    [
        "customers", "products", "product_images", "stock_movements", "orders", "order_items",
        "payments", "credits", "payment_receipts", "store_settings",
    ];

    private const string InsertProductReturningCode = """
        insert into products (name, unit_price, status)
        values ('Cookie de teste', 5.00, 'active')
        returning code
        """;

    [Fact]
    public async Task Migrations_CreateEveryTableWithRowLevelSecurityOn()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();

        var tablesFound = await scope.QuerySingleAsync<long>(
            "select count(*) from pg_tables where schemaname = 'public' and tablename = any(@tables)",
            new NpgsqlParameter("tables", ExpectedTables));
        var tablesWithoutRowLevelSecurity = await scope.CountRowsAsync(
            "select tablename from pg_tables where schemaname = 'public' and not rowsecurity");

        tablesFound.ShouldBe(ExpectedTables.Length);
        tablesWithoutRowLevelSecurity.ShouldBe(0);
    }

    [Fact]
    public async Task StoreSettings_HasOneRowWithSundayMondayAndSaturdayRestricted_RN18()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();

        var rows = await scope.QuerySingleAsync<long>("select count(*) from store_settings");
        var restrictedWeekdays = await scope.QuerySingleAsync<int[]>("select restricted_weekdays from store_settings where id = 1");

        rows.ShouldBe(1);
        restrictedWeekdays.ShouldBe([(int)DayOfWeek.Sunday, (int)DayOfWeek.Monday, (int)DayOfWeek.Saturday]);
    }

    [Fact]
    public async Task NewProducts_ReceiveSequentialCodes_RN20()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();

        var firstCode = await scope.QuerySingleAsync<string>(InsertProductReturningCode);
        var secondCode = await scope.QuerySingleAsync<string>(InsertProductReturningCode);

        firstCode.ShouldMatch(@"^EC\d{3,}$");
        NumberOf(secondCode).ShouldBe(NumberOf(firstCode) + 1);
    }

    [Fact]
    public async Task ProductCode_KeepsGrowingAfterEC999_RN20()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        await scope.ExecuteAsync("select setval('product_code_seq', 999)");

        var code = await scope.QuerySingleAsync<string>(InsertProductReturningCode);

        code.ShouldBe("EC1000");
    }

    [Fact]
    public async Task NewProduct_IsNotMadeToOrderByDefault()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();

        var isMadeToOrder = await scope.QuerySingleAsync<bool>("""
            insert into products (name, unit_price, status)
            values ('Cookie de teste', 5.00, 'active')
            returning made_to_order
            """);

        isMadeToOrder.ShouldBeFalse();
    }

    [Theory]
    [InlineData("insert into store_settings (id) values (2)")]
    [InlineData("insert into products (name, unit_price, stock_quantity, status) values ('X', 1, -1, 'active')")]
    [InlineData("insert into products (name, unit_price, status) values ('X', -1, 'active')")]
    [InlineData("insert into products (name, unit_price, status) values ('X', 1, 'sold_out')")]
    public async Task InvalidData_IsRejectedByCheckConstraints(string invalidInsert)
    {
        await using var scope = await database.BeginRolledBackScopeAsync();

        var error = await Should.ThrowAsync<PostgresException>(() => scope.ExecuteAsync(invalidInsert));

        error.SqlState.ShouldBe(PostgresErrorCodes.CheckViolation);
    }

    private static int NumberOf(string productCode) =>
        int.Parse(productCode["EC".Length..], CultureInfo.InvariantCulture);
}
