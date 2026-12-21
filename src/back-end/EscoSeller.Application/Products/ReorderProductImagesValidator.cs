using FluentValidation;

namespace EscoSeller.Application.Products;

public sealed class ReorderProductImagesValidator : AbstractValidator<ReorderProductImagesRequest>
{
    public ReorderProductImagesValidator()
    {
        RuleFor(request => request.ImageIds).NotNull().WithMessage("Informe a ordem das fotos.");
    }
}
