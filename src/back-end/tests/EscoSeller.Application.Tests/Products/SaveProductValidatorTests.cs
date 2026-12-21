using EscoSeller.Application.Products;
using EscoSeller.Domain.Products;

namespace EscoSeller.Application.Tests.Products;

public sealed class SaveProductValidatorTests
{
    private static readonly SaveProductRequest ValidRequest = new("Cookie Red Velvet", "Com chocolate branco", 12.50m, IsMadeToOrder: false);
    private readonly SaveProductValidator _validator = new();

    [Fact]
    public void Validate_WithNameAndPrice_IsValid()
    {
        var result = _validator.Validate(ValidRequest with { Description = null });

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    [InlineData("Cookie\tRed Velvet")]
    [InlineData("Cookie\u2028Red Velvet")]
    public void Validate_WithMissingOrInvalidName_FailsOnTheName(string? name)
    {
        var invalidFields = InvalidFieldsOf(ValidRequest with { Name = name });

        invalidFields.ShouldBe([nameof(SaveProductRequest.Name)]);
    }

    [Fact]
    public void Validate_IgnoresTheSpacesAroundTheName()
    {
        var longestName = new string('a', Product.NameMaxLength);

        var result = _validator.Validate(ValidRequest with { Name = $"  {longestName}\t" });

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(10000)]
    [InlineData(12.505)]
    public void Validate_WithInvalidPrice_FailsOnThePrice(decimal unitPrice)
    {
        var invalidFields = InvalidFieldsOf(ValidRequest with { UnitPrice = unitPrice });

        invalidFields.ShouldBe([nameof(SaveProductRequest.UnitPrice)]);
    }

    [Fact]
    public void Validate_WithoutPrice_AsksForIt()
    {
        var result = _validator.Validate(ValidRequest with { UnitPrice = null });

        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe("Informe o preço.");
    }

    [Fact]
    public void Validate_WithDescriptionLongerThanTheLimit_FailsOnTheDescription()
    {
        var tooLongDescription = new string('a', Product.DescriptionMaxLength + 1);

        var invalidFields = InvalidFieldsOf(ValidRequest with { Description = tooLongDescription });

        invalidFields.ShouldBe([nameof(SaveProductRequest.Description)]);
    }

    [Fact]
    public void Validate_WithANullCharacterInTheDescription_FailsOnTheDescription()
    {
        var invalidFields = InvalidFieldsOf(ValidRequest with { Description = "Massa\0vermelha" });

        invalidFields.ShouldBe([nameof(SaveProductRequest.Description)]);
    }

    [Fact]
    public void Validate_WithoutSayingIfItIsMadeToOrder_AsksForIt()
    {
        var invalidFields = InvalidFieldsOf(ValidRequest with { IsMadeToOrder = null });

        invalidFields.ShouldBe([nameof(SaveProductRequest.IsMadeToOrder)]);
    }

    private IEnumerable<string> InvalidFieldsOf(SaveProductRequest request) =>
        _validator.Validate(request).Errors.Select(error => error.PropertyName).Distinct();
}
