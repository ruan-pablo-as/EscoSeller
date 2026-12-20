using EscoSeller.Domain;
using FluentValidation;

namespace EscoSeller.Application.Products;

/// <summary>Manual correction of the stock of one product: a recount, a loss, a discard (ADM-04, RN-23).</summary>
public sealed class AdjustStock(IProductRepository products, IValidator<AdjustStockRequest> validator)
{
    /// <returns>False when the product does not exist.</returns>
    /// <exception cref="ValidationException">The quantity or the notes are invalid.</exception>
    /// <exception cref="DomainRuleException">The product does not use stock, or the stock would become negative.</exception>
    public async Task<bool> ExecuteAsync(Guid ownerUserId, Guid productId, AdjustStockRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var product = await products.FindAsync(productId, cancellationToken);
        if (product is null)
        {
            return false;
        }

        var adjustment = product.CreateAdjustmentMovement(request.QuantityChange, request.Notes, ownerUserId);
        if (!await products.ApplyStockMovementsAsync([adjustment], cancellationToken))
        {
            throw new DomainRuleException("O estoque mudou enquanto você salvava. Confira e tente de novo.");
        }

        return true;
    }
}
