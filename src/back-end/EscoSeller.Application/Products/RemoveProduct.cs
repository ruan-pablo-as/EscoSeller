using EscoSeller.Domain.Products;

namespace EscoSeller.Application.Products;

/// <summary>Deletes a product that was never sold, with its photos; any other is discontinued (ADM-05, RN-03).</summary>
public sealed class RemoveProduct(IProductRepository products, IProductImageStorage storage, TimeProvider clock)
{
    /// <returns>Null when the product does not exist.</returns>
    public async Task<ProductRemoval?> ExecuteAsync(Guid productId, CancellationToken cancellationToken)
    {
        var product = await products.FindAsync(productId, cancellationToken);
        if (product is null)
        {
            return null;
        }

        var imagePaths = product.Images.Select(image => image.StoragePath).ToList();
        if (await products.TryDeleteAsync(product, cancellationToken))
        {
            // The product is already gone: a closed page must not leave its files behind.
            await storage.DeleteAsync(imagePaths, CancellationToken.None);
            return new ProductRemoval(ProductRemovalOutcome.Deleted);
        }

        product.ChangeStatus(ProductStatus.Discontinued, clock.GetUtcNow());
        await products.SaveChangesAsync(cancellationToken);
        return new ProductRemoval(ProductRemovalOutcome.Discontinued);
    }
}
