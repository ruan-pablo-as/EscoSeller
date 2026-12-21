using FluentValidation;

namespace EscoSeller.Application.Products;

public sealed class ReorderProductImages(
    IProductRepository products,
    IValidator<ReorderProductImagesRequest> validator,
    GetProduct getProduct)
{
    public async Task<ProductDetails?> ExecuteAsync(Guid productId, ReorderProductImagesRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var imageIds = request.ImageIds ?? throw new InvalidOperationException("The validator requires the image ids.");

        var product = await products.FindAsync(productId, cancellationToken);
        if (product is null)
        {
            return null;
        }

        if (!product.HasExactlyTheImages(imageIds))
        {
            throw new ConcurrentChangeException();
        }

        product.ReorderImages(imageIds);
        if (!await products.TrySaveImagesAsync(product, cancellationToken))
        {
            throw new ConcurrentChangeException();
        }

        return await getProduct.ExecuteAsync(productId, cancellationToken);
    }
}
