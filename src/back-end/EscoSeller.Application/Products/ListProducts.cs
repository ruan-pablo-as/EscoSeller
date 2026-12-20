namespace EscoSeller.Application.Products;

public sealed class ListProducts(IProductRepository products)
{
    public async Task<IReadOnlyList<ProductSummary>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var allProducts = await products.ListAsync(cancellationToken);
        return allProducts.Select(ProductSummary.From).ToList();
    }
}
