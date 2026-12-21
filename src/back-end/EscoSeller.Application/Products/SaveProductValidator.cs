using EscoSeller.Domain;
using EscoSeller.Domain.Products;
using FluentValidation;

namespace EscoSeller.Application.Products;

public sealed class SaveProductValidator : AbstractValidator<SaveProductRequest>
{
    public SaveProductValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty().WithMessage("Informe o nome do produto.")
            .Must(name => name.TrimOrEmpty().Length <= Product.NameMaxLength).WithMessage($"Use no máximo {Product.NameMaxLength} caracteres.")
            .Must(name => !SingleLineText.HasInvalidCharacters(name.TrimOrEmpty())).WithMessage("O nome tem caracteres inválidos.");

        RuleFor(request => request.Description)
            .Must(description => description.TrimOrEmpty().Length <= Product.DescriptionMaxLength)
            .WithMessage($"Use no máximo {Product.DescriptionMaxLength} caracteres.")
            .Must(description => !MultilineText.HasInvalidCharacters(description.TrimOrEmpty()))
            .WithMessage("A descrição tem caracteres inválidos.");

        RuleFor(request => request.UnitPrice)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Informe o preço.")
            .GreaterThan(0).WithMessage("O preço precisa ser maior que zero.")
            .LessThanOrEqualTo(Product.MaxUnitPrice).WithMessage(Product.UnitPriceAboveMaxMessage)
            .Must(unitPrice => Money.IsInWholeCents(unitPrice ?? 0)).WithMessage("Use no máximo duas casas decimais.");

        RuleFor(request => request.IsMadeToOrder)
            .NotNull().WithMessage("Informe se o produto é sob encomenda.");
    }
}
