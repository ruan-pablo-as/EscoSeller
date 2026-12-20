using EscoSeller.Domain.Products;
using FluentValidation;

namespace EscoSeller.Application.Products;

/// <summary>The new product is a draft with no stock, hidden from the customers until it is published (RN-01).</summary>
public sealed class CreateProduct(
    IProductRepository products,
    IValidator<SaveProductRequest> validator,
    GetProduct getProduct,
    TimeProvider clock)
{
    /// <exception cref="ValidationException">Some field is invalid.</exception>
    public async Task<ProductDetails> ExecuteAsync(SaveProductRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var product = Product.CreateDraft(request.ToProductData(), clock.GetUtcNow());
        products.Add(product);
        await products.SaveChangesAsync(cancellationToken);

        return await getProduct.ExecuteAsync(product.Id, cancellationToken)
            ?? throw new InvalidOperationException("The product was just created, so it must exist.");
    }
}
