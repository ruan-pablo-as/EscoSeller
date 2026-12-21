using EscoSeller.Application;
using EscoSeller.Application.Products;
using EscoSeller.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EscoSeller.Infra.Data.Repositories;

internal sealed class ProductRepository(EscoSellerDbContext database) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> ListAsync(CancellationToken cancellationToken) =>
        await database.Products
            .AsNoTracking()
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .ToListAsync(cancellationToken);

    public Task<Product?> FindAsync(Guid productId, CancellationToken cancellationToken) =>
        database.Products.SingleOrDefaultAsync(product => product.Id == productId, cancellationToken);

    public Task<Product?> ReadAsync(Guid productId, CancellationToken cancellationToken) =>
        database.Products.AsNoTracking().SingleOrDefaultAsync(product => product.Id == productId, cancellationToken);

    public async Task<IReadOnlyList<Product>> FindManyAsync(IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken) =>
        await database.Products
            .Where(product => productIds.Contains(product.Id))
            .ToListAsync(cancellationToken);

    public async Task<bool> HasHistoryAsync(Guid productId, CancellationToken cancellationToken)
    {
        var wasOrdered = await database.OrderItems.AnyAsync(item => item.ProductId == productId, cancellationToken);
        return wasOrdered || await database.Credits.AnyAsync(credit => credit.ProductId == productId, cancellationToken);
    }

    public void Add(Product product) => database.Products.Add(product);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => database.SaveChangesAsync(cancellationToken);

    // The database decides: asking first and deleting later would leave a gap for an order to arrive in between.
    public async Task<bool> TryDeleteAsync(Product product, CancellationToken cancellationToken)
    {
        database.Products.Remove(product);
        try
        {
            await database.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException error) when (IsStillInUse(error))
        {
            database.Entry(product).State = EntityState.Unchanged;
            return false;
        }
    }

    public async Task<bool> ApplyStockMovementsAsync(IReadOnlyCollection<StockMovement> movements, CancellationToken cancellationToken)
    {
        await using var transaction = await database.Database.BeginTransactionAsync(cancellationToken);

        // Always in the same order, so two operations on the same products wait for each other instead of deadlocking.
        foreach (var movement in movements.OrderBy(movement => movement.ProductId))
        {
            if (!await TryChangeStockAsync(movement.ProductId, movement.QuantityChange, cancellationToken))
            {
                return false;
            }
        }

        database.StockMovements.AddRange(movements);
        await database.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ApplyRecountAsync(StockMovement recount, int expectedStockQuantity, CancellationToken cancellationToken)
    {
        await using var transaction = await database.Database.BeginTransactionAsync(cancellationToken);

        var changedProducts = await database.Products
            .Where(product => product.Id == recount.ProductId && product.StockQuantity == expectedStockQuantity)
            .ExecuteUpdateAsync(
                update => update.SetProperty(product => product.StockQuantity, product => product.StockQuantity + recount.QuantityChange),
                cancellationToken);
        if (changedProducts != 1)
        {
            return false;
        }

        database.StockMovements.Add(recount);
        await database.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<Page<StockMovement>> ListStockMovementsAsync(Guid productId, PageRequest page, CancellationToken cancellationToken)
    {
        var movementsOfProduct = database.StockMovements
            .AsNoTracking()
            .Where(movement => movement.ProductId == productId);

        var totalCount = await movementsOfProduct.CountAsync(cancellationToken);
        var items = await movementsOfProduct
            .OrderByDescending(movement => movement.CreatedAt)
            .ThenBy(movement => movement.Id)
            .Skip(page.ItemsToSkip)
            .Take(page.Size)
            .ToListAsync(cancellationToken);

        return new Page<StockMovement>(items, totalCount);
    }

    // PostgreSQL 17 reports "on delete restrict" as a foreign key violation; from version 18 on, as a restrict violation.
    private static bool IsStillInUse(DbUpdateException error) =>
        error.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation or PostgresErrorCodes.RestrictViolation };

    /// <summary>Relative and conditional in a single statement, so a sale at the same time is never lost (docs/04).</summary>
    private async Task<bool> TryChangeStockAsync(Guid productId, int quantityChange, CancellationToken cancellationToken)
    {
        var changedProducts = await database.Products
            .Where(product => product.Id == productId)
            .Where(product => product.StockQuantity + quantityChange >= 0)
            .ExecuteUpdateAsync(
                update => update.SetProperty(product => product.StockQuantity, product => product.StockQuantity + quantityChange),
                cancellationToken);

        return changedProducts == 1;
    }
}
