namespace EscoSeller.Application.Products;

public sealed class GetProduct(IProductRepository products, IProductImageStorage storage)
{
    /// <returns>Null when the product does not exist.</returns>
    public async Task<ProductDetails?> ExecuteAsync(Guid productId, CancellationToken cancellationToken)
    {
        var product = await products.ReadAsync(productId, cancellationToken);
        if (product is null)
        {
            return null;
        }

        var hasHistory = await products.HasHistoryAsync(productId, cancellationToken);
        return ProductDetails.From(product, canBeDeleted: !hasHistory, storage);
    }
}
