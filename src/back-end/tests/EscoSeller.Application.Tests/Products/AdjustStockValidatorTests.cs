using EscoSeller.Application.Products;
using EscoSeller.Domain.Products;

namespace EscoSeller.Application.Tests.Products;

public sealed class AdjustStockValidatorTests
{
    private readonly AdjustStockValidator _validator = new();

    [Theory]
    [InlineData(0, null)]
    [InlineData(22, "Recontagem")]
    [InlineData(StockMovement.MaxQuantity, null)]
    public void Validate_WithACountInsideTheLimits_IsValid(int countedQuantity, string? notes)
    {
        var result = _validator.Validate(new AdjustStockRequest(countedQuantity, ExpectedStockQuantity: 5, notes));

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData(-1)]
    [InlineData(StockMovement.MaxQuantity + 1)]
    public void Validate_WithoutAValidCount_FailsOnTheCount(int? countedQuantity)
    {
        var result = _validator.Validate(new AdjustStockRequest(countedQuantity, ExpectedStockQuantity: 5, Notes: null));

        result.Errors.ShouldHaveSingleItem().PropertyName.ShouldBe(nameof(AdjustStockRequest.CountedQuantity));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(-1)]
    public void Validate_WithoutTheStockThePageShowed_AsksToReload(int? expectedStockQuantity)
    {
        var result = _validator.Validate(new AdjustStockRequest(3, expectedStockQuantity, Notes: null));

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(AdjustStockRequest.ExpectedStockQuantity));
        error.ErrorMessage.ShouldBe("Recarregue a página e conte de novo.");
    }

    [Fact]
    public void Validate_WithNotesLongerThanTheLimit_FailsOnTheNotes()
    {
        var tooLongNotes = new string('a', StockMovement.NotesMaxLength + 1);

        var result = _validator.Validate(new AdjustStockRequest(3, ExpectedStockQuantity: 5, tooLongNotes));

        result.Errors.ShouldHaveSingleItem().PropertyName.ShouldBe(nameof(AdjustStockRequest.Notes));
    }

    [Theory]
    [InlineData("Recon\0tagem")]
    [InlineData("Recon\u2028tagem")]
    [InlineData("\u202Emegatnocer")]
    public void Validate_WithAnInvisibleCharacterInTheNotes_FailsOnTheNotes(string notes)
    {
        var result = _validator.Validate(new AdjustStockRequest(3, ExpectedStockQuantity: 5, notes));

        result.Errors.ShouldHaveSingleItem().PropertyName.ShouldBe(nameof(AdjustStockRequest.Notes));
    }
}
