using EscoSeller.Domain.Orders;
using EscoSeller.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EscoSeller.WebApi.IntegrationTests.Database;

[Collection(nameof(DatabaseTestsGroup))]
public sealed class EntityMappingTests(DatabaseFixture database)
{
    [Fact]
    public async Task EfCore_ReadsProductWrittenBySql()
    {
        var productId = Guid.NewGuid();
        await database.ExecuteAndCommitAsync(
            "insert into products (id, name, unit_price, made_to_order, status) values (@id, 'Cookie Red Velvet', 12.50, true, 'inactive')",
            new NpgsqlParameter("id", productId));
        await using var context = database.CreateContext();

        var product = await context.Products.SingleAsync(p => p.Id == productId, TestContext.Current.CancellationToken);

        product.Status.ShouldBe(ProductStatus.Inactive);
        product.UnitPrice.ShouldBe(12.50m);
        product.IsMadeToOrder.ShouldBeTrue();
        product.StockQuantity.ShouldBe(0);
        product.Code.ShouldStartWith("EC");
    }

    [Fact]
    public async Task EfCore_ReadsMultiWordEnumStoredAsSnakeCase()
    {
        var customerId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        await database.ExecuteAndCommitAsync(
            """
            insert into customers (id, full_name) values (@customerId, 'Cliente do teste de mapeamento');
            insert into orders (id, customer_id, created_by, origin, status, total_amount)
            values (@orderId, @customerId, @ownerId, 'admin', 'awaiting_customer_approval', 8.00);
            """,
            new NpgsqlParameter("customerId", customerId),
            new NpgsqlParameter("orderId", orderId),
            new NpgsqlParameter("ownerId", TestUsers.Owner));
        await using var context = database.CreateContext();

        var order = await context.Orders.SingleAsync(o => o.Id == orderId, TestContext.Current.CancellationToken);

        order.Status.ShouldBe(OrderStatus.AwaitingCustomerApproval);
        order.Origin.ShouldBe(OrderOrigin.Admin);
    }
}
