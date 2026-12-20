using System.Text.Json;
using EscoSeller.Application.Products;

namespace EscoSeller.Application.Tests.Products;

public sealed class RegisterProductionValidatorTests
{
    private static readonly Guid RedVelvetId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    private static readonly Guid BrownieId = Guid.Parse("10000000-0000-0000-0000-000000000002");
    private readonly RegisterProductionValidator _validator = new();

    [Fact]
    public void Validate_WithOneQuantityPerProduct_IsValid()
    {
        var request = new RegisterProductionRequest([new ProducedItem(RedVelvetId, 24), new ProducedItem(BrownieId, 12)]);

        var result = _validator.Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Validate_WithoutTheList_AsksForAProduct()
    {
        MessagesOf(new RegisterProductionRequest(null)).ShouldBe(["Informe a quantidade de pelo menos um produto."]);
    }

    [Fact]
    public void Validate_WithAnEmptyList_AsksForAProduct()
    {
        MessagesOf(new RegisterProductionRequest([])).ShouldBe(["Informe a quantidade de pelo menos um produto."]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(10001)]
    public void Validate_WithQuantityOutsideTheLimits_IsInvalid(int quantity)
    {
        var request = new RegisterProductionRequest([new ProducedItem(RedVelvetId, quantity)]);

        MessagesOf(request).ShouldBe(["Cada quantidade precisa ser de 1 a 10000."]);
    }

    [Fact]
    public void Validate_WithANullInsideTheList_IsInvalid()
    {
        var request = JsonSerializer.Deserialize<RegisterProductionRequest>("""{ "items": [null] }""", JsonSerializerOptions.Web);

        MessagesOf(request.ShouldNotBeNull()).ShouldBe(["Cada quantidade precisa ser de 1 a 10000."]);
    }

    [Fact]
    public void Validate_WithTooManyProducts_IsInvalid()
    {
        var items = Enumerable.Range(0, 201).Select(_ => new ProducedItem(Guid.NewGuid(), 1)).ToList();

        MessagesOf(new RegisterProductionRequest(items)).ShouldBe(["Lance no máximo 200 produtos por vez."]);
    }

    [Fact]
    public void Validate_WithTheSameProductTwice_IsInvalid()
    {
        var request = new RegisterProductionRequest([new ProducedItem(RedVelvetId, 10), new ProducedItem(RedVelvetId, 5)]);

        MessagesOf(request).ShouldBe(["O mesmo produto aparece mais de uma vez."]);
    }

    private IEnumerable<string> MessagesOf(RegisterProductionRequest request) =>
        _validator.Validate(request).Errors.Select(error => error.ErrorMessage);
}
