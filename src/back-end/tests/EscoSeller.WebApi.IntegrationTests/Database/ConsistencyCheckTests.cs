using Npgsql;

namespace EscoSeller.WebApi.IntegrationTests.Database;

/// <summary>The "balance + statement" reference query of docs/04 (src/back-end/database/check-consistency.sql).</summary>
[Collection(nameof(DatabaseTestsGroup))]
public sealed class ConsistencyCheckTests(DatabaseFixture database)
{
    private const string SeedScript = "seed-development.sql";
    private const string ConsistencyCheckScript = "check-consistency.sql";

    private static readonly Guid SeedCustomerId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid SeedProductId = Guid.Parse("10000000-0000-0000-0000-000000000001");

    [Fact]
    public async Task DevelopmentSeed_IsConsistent()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        await scope.RunScriptAsync(SeedScript);

        var problems = await scope.CountRowsOfScriptAsync(ConsistencyCheckScript);

        problems.ShouldBe(0);
    }

    [Fact]
    public async Task ConsistencyCheck_ReportsBalanceThatDoesNotMatchTheStatement_RN10()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        await scope.RunScriptAsync(SeedScript);
        await scope.ExecuteAsync(
            "update customers set balance = 0 where id = @customerId", new NpgsqlParameter("customerId", SeedCustomerId));

        var problems = await scope.CountRowsOfScriptAsync(ConsistencyCheckScript);

        problems.ShouldBe(1);
    }

    [Fact]
    public async Task ConsistencyCheck_ReportsStockThatDoesNotMatchTheMovements_RN23()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        await scope.RunScriptAsync(SeedScript);
        await scope.ExecuteAsync(
            "update products set stock_quantity = 99 where id = @productId", new NpgsqlParameter("productId", SeedProductId));

        var problems = await scope.CountRowsOfScriptAsync(ConsistencyCheckScript);

        problems.ShouldBe(1);
    }
}
