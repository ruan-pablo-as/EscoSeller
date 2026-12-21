using EscoSeller.Domain;
using EscoSeller.Domain.Products;
using FluentValidation;

namespace EscoSeller.Application.Products;

public sealed class AdjustStockValidator : AbstractValidator<AdjustStockRequest>
{
    public AdjustStockValidator()
    {
        RuleFor(request => request.QuantityChange)
            .NotEqual(0).WithMessage("Informe quanto entra ou sai do estoque.")
            .InclusiveBetween(-StockMovement.MaxQuantity, StockMovement.MaxQuantity)
            .WithMessage($"Use no máximo {StockMovement.MaxQuantity} unidades por lançamento.");

        RuleFor(request => request.Notes)
            .Must(notes => notes.TrimOrEmpty().Length <= StockMovement.NotesMaxLength)
            .WithMessage($"Use no máximo {StockMovement.NotesMaxLength} caracteres.")
            .Must(notes => !SingleLineText.HasInvalidCharacters(notes.TrimOrEmpty()))
            .WithMessage("A observação tem caracteres inválidos.");
    }
}
