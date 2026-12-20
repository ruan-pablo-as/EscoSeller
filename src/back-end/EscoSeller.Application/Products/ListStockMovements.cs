namespace EscoSeller.Application.Products;

public sealed class ListStockMovements(IProductRepository products)
{
    /// <returns>Null when the product does not exist.</returns>
    public async Task<Page<StockMovementEntry>?> ExecuteAsync(Guid productId, PageRequest page, CancellationToken cancellationToken)
    {
        if (await products.ReadAsync(productId, cancellationToken) is null)
        {
            return null;
        }

        var movements = await products.ListStockMovementsAsync(productId, page, cancellationToken);
        return new Page<StockMovementEntry>(movements.Items.Select(StockMovementEntry.From).ToList(), movements.TotalCount);
    }
}
