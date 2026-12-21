using EscoSeller.Domain;
using FluentValidation;

namespace EscoSeller.Application.Products;

/// <summary>Recount of the stock of one product: the owner says how many units there are now (ADM-04, RN-23).</summary>
public sealed class AdjustStock(IProductRepository products, IValidator<AdjustStockRequest> validator)
{
    /// <returns>False when the product does not exist.</returns>
    /// <exception cref="ValidationException">The counted quantity, the stock the page showed or the notes are invalid.</exception>
    /// <exception cref="DomainRuleException">The product does not use stock, or the stock is already the counted quantity.</exception>
    /// <exception cref="ConcurrentChangeException">
    /// The stock is no longer the one the page showed: a sale, a production or another recount came in while the owner
    /// counted (D-83).
    /// </exception>
    public async Task<bool> ExecuteAsync(Guid ownerUserId, Guid productId, AdjustStockRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var countedQuantity = request.CountedQuantity ?? throw new InvalidOperationException("The validator requires the counted quantity.");
        var expectedStockQuantity = request.ExpectedStockQuantity
            ?? throw new InvalidOperationException("The validator requires the stock the page showed.");

        var product = await products.FindAsync(productId, cancellationToken);
        if (product is null)
        {
            return false;
        }

        // Before the stock the page showed: when the stock is already the count, there is nothing to save, whatever
        // changed it. The same count sent again after the connection dropped ends here too.
        var recount = product.CreateRecountMovement(countedQuantity, request.Notes, ownerUserId);
        if (product.StockQuantity != expectedStockQuantity)
        {
            throw new ConcurrentChangeException();
        }

        // Saved only if the stock is still the one read above: another movement may have come in at the same moment.
        if (!await products.ApplyRecountAsync(recount, expectedStockQuantity, cancellationToken))
        {
            throw new ConcurrentChangeException();
        }

        return true;
    }
}
