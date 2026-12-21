using EscoSeller.Domain;
using EscoSeller.Domain.Products;
using FluentValidation;

namespace EscoSeller.Application.Products;

public sealed class AdjustStockValidator : AbstractValidator<AdjustStockRequest>
{
    public AdjustStockValidator()
    {
        RuleFor(request => request.CountedQuantity)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Informe quantas unidades você tem agora.")
            .InclusiveBetween(0, StockMovement.MaxQuantity).WithMessage($"Informe de 0 a {StockMovement.MaxQuantity} unidades.");

        // Only an old page leaves it out: reloading brings the page that sends it.
        RuleFor(request => request.ExpectedStockQuantity)
            .Must(stock => stock is >= 0).WithMessage("Recarregue a página e conte de novo.");

        RuleFor(request => request.Notes)
            .Must(notes => notes.TrimOrEmpty().Length <= StockMovement.NotesMaxLength)
            .WithMessage($"Use no máximo {StockMovement.NotesMaxLength} caracteres.")
            .Must(notes => !SingleLineText.HasInvalidCharacters(notes.TrimOrEmpty()))
            .WithMessage("A observação tem caracteres inválidos.");
    }
}
