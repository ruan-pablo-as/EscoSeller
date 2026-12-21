using EscoSeller.Domain;
using EscoSeller.Domain.Customers;
using FluentValidation;

namespace EscoSeller.Application.Customers;

public sealed class UpdateMyProfileValidator : AbstractValidator<UpdateMyProfileRequest>
{
    public UpdateMyProfileValidator()
    {
        RuleFor(request => request.FullName)
            .Must(fullName => !string.IsNullOrWhiteSpace(fullName)).WithMessage("Informe o seu nome.")
            .MaximumLength(Customer.FullNameMaxLength).WithMessage($"Use no máximo {Customer.FullNameMaxLength} caracteres.")
            .Must(fullName => fullName is null || !SingleLineText.HasInvalidCharacters(fullName)).WithMessage("O nome tem caracteres inválidos.");

        RuleFor(request => request.Phone)
            .Must(phone => CustomerPhone.Normalize(phone) is not null).WithMessage("Informe um telefone com DDD.");
    }
}
