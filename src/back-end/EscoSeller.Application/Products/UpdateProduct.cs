using FluentValidation;

namespace EscoSeller.Application.Products;

public sealed class UpdateProduct(
    IProductRepository products,
    IValidator<SaveProductRequest> validator,
    GetProduct getProduct,
    TimeProvider clock)
{
    /// <returns>Null when the product does not exist.</returns>
    /// <exception cref="ValidationException">Some field is invalid.</exception>
    /// <exception cref="ConcurrentChangeException">The product changed after the owner opened it.</exception>
    public async Task<ProductDetails?> ExecuteAsync(Guid productId, SaveProductRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var product = await products.FindAsync(productId, cancellationToken);
        if (product is null)
        {
            return null;
        }

        if (product.UpdatedAt != request.ExpectedUpdatedAt)
        {
            throw new ConcurrentChangeException();
        }

        product.Update(request.ToProductData(), clock.GetUtcNow());
        await products.SaveChangesAsync(cancellationToken);

        return await getProduct.ExecuteAsync(productId, cancellationToken);
    }
}
