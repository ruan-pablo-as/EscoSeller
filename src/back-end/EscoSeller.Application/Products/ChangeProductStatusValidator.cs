using FluentValidation;

namespace EscoSeller.Application.Products;

public sealed class ChangeProductStatusValidator : AbstractValidator<ChangeProductStatusRequest>
{
    public ChangeProductStatusValidator()
    {
        RuleFor(request => request.Status).NotNull().WithMessage("Escolha o status do produto.");
    }
}
