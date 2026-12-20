using EscoSeller.Domain.Products;

namespace EscoSeller.Application.Products;

/// <summary>Deletes a product that was never sold; any other is discontinued (ADM-05, RN-03).</summary>
public sealed class RemoveProduct(IProductRepository products, TimeProvider clock)
{
    /// <returns>Null when the product does not exist.</returns>
    public async Task<ProductRemoval?> ExecuteAsync(Guid productId, CancellationToken cancellationToken)
    {
        var product = await products.FindAsync(productId, cancellationToken);
        if (product is null)
        {
            return null;
        }

        if (await products.TryDeleteAsync(product, cancellationToken))
        {
            return new ProductRemoval(ProductRemovalOutcome.Deleted);
        }

        product.ChangeStatus(ProductStatus.Discontinued, clock.GetUtcNow());
        await products.SaveChangesAsync(cancellationToken);
        return new ProductRemoval(ProductRemovalOutcome.Discontinued);
    }
}
