using FluentValidation;

namespace EscoSeller.Application.Products;

/// <summary>Publish, pause, discontinue or bring back a product (ADM-03, RN-01).</summary>
public sealed class ChangeProductStatus(
    IProductRepository products,
    IValidator<ChangeProductStatusRequest> validator,
    GetProduct getProduct,
    TimeProvider clock)
{
    /// <returns>Null when the product does not exist.</returns>
    /// <exception cref="ValidationException">The status is missing.</exception>
    /// <exception cref="ConcurrentChangeException">The product changed after the owner opened it.</exception>
    public async Task<ProductDetails?> ExecuteAsync(Guid productId, ChangeProductStatusRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var newStatus = request.Status ?? throw new InvalidOperationException("The validator requires a status.");

        var product = await products.FindAsync(productId, cancellationToken);
        if (product is null)
        {
            return null;
        }

        if (product.UpdatedAt != request.ExpectedUpdatedAt)
        {
            throw new ConcurrentChangeException();
        }

        product.ChangeStatus(newStatus, clock.GetUtcNow());
        await products.SaveChangesAsync(cancellationToken);

        return await getProduct.ExecuteAsync(productId, cancellationToken);
    }
}
