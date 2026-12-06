using Npgsql;

namespace EscoSeller.WebApi.IntegrationTests.Database;

/// <summary>Rules between tables that the database enforces by itself (foreign keys).</summary>
[Collection(nameof(DatabaseTestsGroup))]
public sealed class IntegrityTests(DatabaseFixture database)
{
    [Fact]
    public async Task PaymentReceipt_CannotPointToAPaymentOfAnotherCustomer()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var receiptOwnerId = await InsertCustomerAsync(scope, "Cliente A");
        var otherCustomerId = await InsertCustomerAsync(scope, "Cliente B");
        var otherCustomerPaymentId = await InsertPaymentAsync(scope, otherCustomerId);

        var error = await Should.ThrowAsync<PostgresException>(() => InsertAcceptedReceiptAsync(scope, receiptOwnerId, otherCustomerPaymentId));

        error.SqlState.ShouldBe(PostgresErrorCodes.ForeignKeyViolation);
    }

    [Fact]
    public async Task Payment_WithAnAcceptedReceipt_CannotBeDeleted_RN13()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var customerId = await InsertCustomerAsync(scope, "Cliente com comprovante");
        var paymentId = await InsertPaymentAsync(scope, customerId);
        await InsertAcceptedReceiptAsync(scope, customerId, paymentId);

        var error = await Should.ThrowAsync<PostgresException>(() =>
            scope.ExecuteAsync("delete from payments where id = @paymentId", new NpgsqlParameter("paymentId", paymentId)));

        error.SqlState.ShouldBe(PostgresErrorCodes.ForeignKeyViolation);
    }

    [Fact]
    public async Task Payment_CanBeDeletedAfterItsReceiptGoesBackToPending_RN13()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var customerId = await InsertCustomerAsync(scope, "Cliente com comprovante");
        var paymentId = await InsertPaymentAsync(scope, customerId);
        await InsertAcceptedReceiptAsync(scope, customerId, paymentId);
        await scope.ExecuteAsync(
            "update payment_receipts set status = 'pending', payment_id = null where payment_id = @paymentId",
            new NpgsqlParameter("paymentId", paymentId));

        await scope.ExecuteAsync("delete from payments where id = @paymentId", new NpgsqlParameter("paymentId", paymentId));

        var remainingPayments = await scope.QuerySingleAsync<long>(
            "select count(*) from payments where id = @paymentId", new NpgsqlParameter("paymentId", paymentId));
        remainingPayments.ShouldBe(0);
    }

    [Fact]
    public async Task Product_AlreadySold_CannotBeDeleted_RN03()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var productId = await InsertProductAsync(scope);
        var customerId = await InsertCustomerAsync(scope, "Cliente que comprou");
        await scope.ExecuteAsync(
            """
            with new_order as (
                insert into orders (customer_id, created_by, origin, status, total_amount)
                values (@customerId, @ownerId, 'admin', 'confirmed', 5.00)
                returning id
            )
            insert into order_items (order_id, product_id, product_name, unit_price, quantity, delivery_date, requires_owner_contact)
            select id, @productId, 'Cookie de teste', 5.00, 1, current_date, false from new_order
            """,
            new NpgsqlParameter("customerId", customerId),
            new NpgsqlParameter("ownerId", TestUsers.Owner),
            new NpgsqlParameter("productId", productId));

        var error = await Should.ThrowAsync<PostgresException>(() => DeleteProductAsync(scope, productId));

        error.SqlState.ShouldBe(PostgresErrorCodes.ForeignKeyViolation);
    }

    [Fact]
    public async Task Product_GivenAsLoyaltyCredit_CannotBeDeleted_RN03()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var productId = await InsertProductAsync(scope);
        var customerId = await InsertCustomerAsync(scope, "Cliente fiel");
        await scope.ExecuteAsync(
            "insert into credits (customer_id, amount, reason, product_id, created_by) values (@customerId, 5.00, 'loyalty', @productId, @ownerId)",
            new NpgsqlParameter("customerId", customerId),
            new NpgsqlParameter("productId", productId),
            new NpgsqlParameter("ownerId", TestUsers.Owner));

        var error = await Should.ThrowAsync<PostgresException>(() => DeleteProductAsync(scope, productId));

        error.SqlState.ShouldBe(PostgresErrorCodes.ForeignKeyViolation);
    }

    [Fact]
    public async Task Product_NeverSold_IsDeletedTogetherWithItsImages_RN03()
    {
        await using var scope = await database.BeginRolledBackScopeAsync();
        var productId = await InsertProductAsync(scope);
        await scope.ExecuteAsync(
            "insert into product_images (product_id, storage_path, sort_order) values (@productId, 'products/teste.webp', 0)",
            new NpgsqlParameter("productId", productId));

        await DeleteProductAsync(scope, productId);

        var remainingImages = await scope.QuerySingleAsync<long>(
            "select count(*) from product_images where product_id = @productId", new NpgsqlParameter("productId", productId));
        remainingImages.ShouldBe(0);
    }

    private static Task<Guid> InsertCustomerAsync(TestDatabaseScope scope, string fullName) =>
        scope.QuerySingleAsync<Guid>(
            "insert into customers (full_name) values (@fullName) returning id", new NpgsqlParameter("fullName", fullName));

    private static Task<Guid> InsertProductAsync(TestDatabaseScope scope) =>
        scope.QuerySingleAsync<Guid>("insert into products (name, unit_price, status) values ('Cookie de teste', 5.00, 'active') returning id");

    private static Task<Guid> InsertPaymentAsync(TestDatabaseScope scope, Guid customerId) =>
        scope.QuerySingleAsync<Guid>(
            "insert into payments (customer_id, amount, paid_at, method, created_by) values (@customerId, 10.00, now(), 'pix', @ownerId) returning id",
            new NpgsqlParameter("customerId", customerId),
            new NpgsqlParameter("ownerId", TestUsers.Owner));

    private static Task InsertAcceptedReceiptAsync(TestDatabaseScope scope, Guid customerId, Guid paymentId) =>
        scope.ExecuteAsync(
            """
            insert into payment_receipts (customer_id, storage_path, informed_amount, status, payment_id, reviewed_at)
            values (@customerId, 'receipts/teste.pdf', 10.00, 'accepted', @paymentId, now())
            """,
            new NpgsqlParameter("customerId", customerId),
            new NpgsqlParameter("paymentId", paymentId));

    private static Task DeleteProductAsync(TestDatabaseScope scope, Guid productId) =>
        scope.ExecuteAsync("delete from products where id = @productId", new NpgsqlParameter("productId", productId));
}
