using EscoSeller.Domain;

namespace EscoSeller.Application.Products;

public sealed class RemoveProductImage(IProductRepository products, IProductImageStorage storage, GetProduct getProduct)
{
    public async Task<ProductDetails?> ExecuteAsync(Guid productId, Guid imageId, CancellationToken cancellationToken)
    {
        var product = await products.FindAsync(productId, cancellationToken);
        if (product is null)
        {
            return null;
        }

        var removed = product.RemoveImage(imageId);
        if (removed is not null)
        {
            if (!await products.TrySaveImagesAsync(product, cancellationToken))
            {
                throw new ConcurrentChangeException();
            }

            // The photo is already gone: a closed page must not leave its file behind.
            await storage.DeleteAsync([removed.StoragePath], CancellationToken.None);
        }

        return await getProduct.ExecuteAsync(productId, cancellationToken);
    }
}
