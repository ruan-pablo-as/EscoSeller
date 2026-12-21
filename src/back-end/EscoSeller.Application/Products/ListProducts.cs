namespace EscoSeller.Application.Products;

public sealed class ListProducts(IProductRepository products, IProductImageStorage storage)
{
    public async Task<IReadOnlyList<ProductSummary>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var allProducts = await products.ListAsync(cancellationToken);
        return allProducts.Select(product => ProductSummary.From(product, storage)).ToList();
    }
}
