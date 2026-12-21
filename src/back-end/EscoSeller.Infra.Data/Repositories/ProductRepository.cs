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
            .Include(product => product.Images.Where(image => image.SortOrder == 0))
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .ToListAsync(cancellationToken);

    public Task<Product?> FindAsync(Guid productId, CancellationToken cancellationToken) =>
        WithImagesInOrder(database.Products).SingleOrDefaultAsync(product => product.Id == productId, cancellationToken);

    public Task<Product?> ReadAsync(Guid productId, CancellationToken cancellationToken) =>
        WithImagesInOrder(database.Products.AsNoTracking()).SingleOrDefaultAsync(product => product.Id == productId, cancellationToken);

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
            KeepEverythingMarkedForDeletion();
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

    public async Task<bool> TrySaveImagesAsync(Product product, CancellationToken cancellationToken)
    {
        await using var transaction = await database.Database.BeginTransactionAsync(cancellationToken);
        if (!await TryRenewVersionAsync(product, cancellationToken))
        {
            return false;
        }

        var newPositions = product.Images.Select(image => (image.Id, image.SortOrder)).ToList();
        await MoveEveryImageToANegativePositionAsync(product, cancellationToken);
        LeavePositionsOutOfSaveChanges(product);
        await database.SaveChangesAsync(cancellationToken);
        if (!await TryMoveEachImageToItsPositionAsync(newPositions, cancellationToken))
        {
            return false;
        }

        // Once the database has it, a page closed at this moment must not make the photo look unsaved: the use case
        // would delete its file.
        await transaction.CommitAsync(CancellationToken.None);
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

    private async Task<bool> TryRenewVersionAsync(Product product, CancellationToken cancellationToken) =>
        await database.Products
            .Where(current => current.Id == product.Id && current.Version == product.Version)
            .ExecuteUpdateAsync(update => update.SetProperty(current => current.UpdatedAt, current => current.UpdatedAt), cancellationToken) == 1;

    private async Task MoveEveryImageToANegativePositionAsync(Product product, CancellationToken cancellationToken) =>
        await database.ProductImages
            .Where(image => image.ProductId == product.Id)
            .ExecuteUpdateAsync(update => update.SetProperty(image => image.SortOrder, image => -1 - image.SortOrder), cancellationToken);

    private void LeavePositionsOutOfSaveChanges(Product product)
    {
        foreach (var image in product.Images)
        {
            var entry = database.Entry(image);
            if (entry.State == EntityState.Modified)
            {
                entry.Property(current => current.SortOrder).IsModified = false;
            }
        }
    }

    private async Task<bool> TryMoveEachImageToItsPositionAsync(
        IReadOnlyList<(Guid ImageId, int SortOrder)> newPositions,
        CancellationToken cancellationToken)
    {
        foreach (var (imageId, sortOrder) in newPositions)
        {
            var movedImages = await database.ProductImages
                .Where(image => image.Id == imageId)
                .ExecuteUpdateAsync(update => update.SetProperty(image => image.SortOrder, sortOrder), cancellationToken);
            if (movedImages != 1)
            {
                return false;
            }
        }

        return true;
    }

    private static IQueryable<Product> WithImagesInOrder(IQueryable<Product> products) =>
        products.Include(product => product.Images.OrderBy(image => image.SortOrder));

    // PostgreSQL 17 reports "on delete restrict" as a foreign key violation; from version 18 on, as a restrict violation.
    private void KeepEverythingMarkedForDeletion()
    {
        foreach (var entry in database.ChangeTracker.Entries().Where(entry => entry.State == EntityState.Deleted))
        {
            entry.State = EntityState.Unchanged;
        }
    }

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
