using EscoSeller.Domain.Products;
using FluentValidation;

namespace EscoSeller.Application.Products;

public sealed class RegisterProductionValidator : AbstractValidator<RegisterProductionRequest>
{
    // Far above the size of the catalog: it only stops an absurdly long request.
    private const int MaxItems = 200;

    public RegisterProductionValidator()
    {
        RuleFor(request => request.Items)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Informe a quantidade de pelo menos um produto.")
            .Must(HaveAtMostMaxItems).WithMessage($"Lance no máximo {MaxItems} produtos por vez.")
            .Must(HaveOnlyValidQuantities).WithMessage($"Cada quantidade precisa ser de 1 a {StockMovement.MaxQuantity}.")
            .Must(HaveNoRepeatedProduct).WithMessage("O mesmo produto aparece mais de uma vez.");
    }

    private static bool HaveAtMostMaxItems(IReadOnlyList<ProducedItem>? items) =>
        items is not null && items.Count <= MaxItems;

    private static bool HaveOnlyValidQuantities(IReadOnlyList<ProducedItem>? items) =>
        items is not null && items.All(HasValidQuantity);

    // The JSON of the request may bring a null inside the list.
    private static bool HasValidQuantity(ProducedItem? item) =>
        item is not null && item.Quantity >= 1 && item.Quantity <= StockMovement.MaxQuantity;

    private static bool HaveNoRepeatedProduct(IReadOnlyList<ProducedItem>? items) =>
        items is not null && items.DistinctBy(item => item.ProductId).Count() == items.Count;
}
