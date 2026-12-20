using EscoSeller.Domain;
using EscoSeller.Domain.Products;
using FluentValidation;

namespace EscoSeller.Application.Products;

/// <summary>Adds the week's production to the stock of several products, all or nothing (ADM-04, RN-23).</summary>
public sealed class RegisterProduction(IProductRepository products, IValidator<RegisterProductionRequest> validator)
{
    private const string ProductNotFound = "Um dos produtos não existe mais. Atualize a página e tente de novo.";

    /// <exception cref="ValidationException">The list is empty or has an invalid quantity.</exception>
    /// <exception cref="DomainRuleException">A product does not exist or does not use stock.</exception>
    public async Task ExecuteAsync(Guid ownerUserId, RegisterProductionRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var producedItems = request.Items ?? [];

        var productIds = producedItems.Select(item => item.ProductId).ToList();
        var producedProducts = await products.FindManyAsync(productIds, cancellationToken);
        var productsById = producedProducts.ToDictionary(product => product.Id);

        var movements = new List<StockMovement>();
        foreach (var item in producedItems)
        {
            var product = productsById.GetValueOrDefault(item.ProductId) ?? throw new DomainRuleException(ProductNotFound);
            movements.Add(product.CreateProductionMovement(item.Quantity, ownerUserId));
        }

        if (!await products.ApplyStockMovementsAsync(movements, cancellationToken))
        {
            throw new DomainRuleException(ProductNotFound);
        }
    }
}
