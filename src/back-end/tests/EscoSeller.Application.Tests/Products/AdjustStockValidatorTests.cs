using EscoSeller.Application.Products;
using EscoSeller.Domain.Products;

namespace EscoSeller.Application.Tests.Products;

public sealed class AdjustStockValidatorTests
{
    private readonly AdjustStockValidator _validator = new();

    [Theory]
    [InlineData(3, "Recontagem")]
    [InlineData(-3, null)]
    [InlineData(StockMovement.MaxQuantity, null)]
    [InlineData(-StockMovement.MaxQuantity, null)]
    public void Validate_WithAQuantityInsideTheLimits_IsValid(int quantityChange, string? notes)
    {
        var result = _validator.Validate(new AdjustStockRequest(quantityChange, notes));

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(StockMovement.MaxQuantity + 1)]
    [InlineData(-StockMovement.MaxQuantity - 1)]
    [InlineData(int.MinValue)]
    public void Validate_WithAQuantityOutsideTheLimits_FailsOnTheQuantity(int quantityChange)
    {
        var result = _validator.Validate(new AdjustStockRequest(quantityChange, Notes: null));

        result.Errors.ShouldHaveSingleItem().PropertyName.ShouldBe(nameof(AdjustStockRequest.QuantityChange));
    }

    [Fact]
    public void Validate_WithNotesLongerThanTheLimit_FailsOnTheNotes()
    {
        var tooLongNotes = new string('a', StockMovement.NotesMaxLength + 1);

        var result = _validator.Validate(new AdjustStockRequest(3, tooLongNotes));

        result.Errors.ShouldHaveSingleItem().PropertyName.ShouldBe(nameof(AdjustStockRequest.Notes));
    }

    [Fact]
    public void Validate_WithANullCharacterInTheNotes_FailsOnTheNotes()
    {
        var result = _validator.Validate(new AdjustStockRequest(3, "Recon\0tagem"));

        result.Errors.ShouldHaveSingleItem().PropertyName.ShouldBe(nameof(AdjustStockRequest.Notes));
    }
}
