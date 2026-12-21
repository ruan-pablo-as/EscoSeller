using EscoSeller.Domain.Products;

namespace EscoSeller.Application.Products;

public interface IProductRepository
{
    /// <summary>Every product, in name order. The catalog is small, so the list has no pages.</summary>
    Task<IReadOnlyList<Product>> ListAsync(CancellationToken cancellationToken);

    /// <summary>The product to be changed: SaveChangesAsync saves what changed in it.</summary>
    Task<Product?> FindAsync(Guid productId, CancellationToken cancellationToken);

    /// <summary>
    /// The product only to be shown, exactly as it is in the database. Also used after saving: the UpdatedAt in memory has
    /// more decimal places than the stored one, so the next edit would be refused (D-82).
    /// </summary>
    Task<Product?> ReadAsync(Guid productId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Product>> FindManyAsync(IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken);

    /// <summary>The product is in an order or was given as a loyalty credit, so it can no longer be deleted (RN-03).</summary>
    Task<bool> HasHistoryAsync(Guid productId, CancellationToken cancellationToken);

    void Add(Product product);

    Task SaveChangesAsync(CancellationToken cancellationToken);

    /// <returns>False when an order or a loyalty credit uses the product. Then nothing changes (RN-03).</returns>
    Task<bool> TryDeleteAsync(Product product, CancellationToken cancellationToken);

    /// <summary>Saves the movements and changes the stock of their products, all or nothing (RN-23).</summary>
    /// <returns>False when a product no longer exists or its stock would become negative. Then nothing is saved.</returns>
    Task<bool> ApplyStockMovementsAsync(IReadOnlyCollection<StockMovement> movements, CancellationToken cancellationToken);

    /// <summary>
    /// Saves a recount only if the stock is still <paramref name="expectedStockQuantity"/>, the value its difference
    /// was calculated from: a sale in the meantime would make the difference wrong (RN-23, D-83).
    /// </summary>
    /// <returns>False when the stock changed in the meantime. Then nothing is saved.</returns>
    Task<bool> ApplyRecountAsync(StockMovement recount, int expectedStockQuantity, CancellationToken cancellationToken);

    Task<bool> TrySaveImagesAsync(Product product, CancellationToken cancellationToken);

    /// <summary>The stock movements of a product, newest first.</summary>
    Task<Page<StockMovement>> ListStockMovementsAsync(Guid productId, PageRequest page, CancellationToken cancellationToken);
}
