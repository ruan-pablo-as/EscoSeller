using EscoSeller.Domain.Products;

namespace EscoSeller.Domain.Tests.Products;

public sealed class ProductTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 20, 12, 0, 0, TimeSpan.Zero);
    private static readonly Guid Owner = Guid.Parse("90000000-0000-0000-0000-000000000001");
    private static readonly ProductData RedVelvet = new("Cookie Red Velvet", "Massa vermelha com gotas de chocolate branco", 12.50m, IsMadeToOrder: false);

    [Fact]
    public void CreateDraft_StartsHiddenAndWithoutStock_RN01()
    {
        var product = Product.CreateDraft(RedVelvet, Now);

        product.Status.ShouldBe(ProductStatus.Draft);
        product.StockQuantity.ShouldBe(0);
        product.CreatedAt.ShouldBe(Now);
    }

    [Fact]
    public void CreateDraft_TrimsTheTextsAndTreatsABlankDescriptionAsEmpty()
    {
        var product = Product.CreateDraft(RedVelvet with { Name = "  Cookie Red Velvet  ", Description = "   " }, Now);

        product.Name.ShouldBe("Cookie Red Velvet");
        product.Description.ShouldBeNull();
    }

    [Theory]
    [InlineData("   ", 12.50, "Informe o nome do produto.")]
    [InlineData("Cookie\u0007Estranho", 12.50, "O nome tem caracteres inválidos.")]
    [InlineData("Cookie\u2028Estranho", 12.50, "O nome tem caracteres inválidos.")]
    [InlineData("Cookie Red Velvet", 0, "O preço precisa ser maior que zero.")]
    [InlineData("Cookie Red Velvet", -1, "O preço precisa ser maior que zero.")]
    [InlineData("Cookie Red Velvet", 10000, "Informe um preço de até R$ 9.999,99.")]
    [InlineData("Cookie Red Velvet", 12.505, "Use no máximo duas casas decimais no preço.")]
    public void CreateDraft_WithInvalidData_ExplainsWhatIsWrong(string name, decimal unitPrice, string message)
    {
        var error = Should.Throw<DomainRuleException>(() => Product.CreateDraft(RedVelvet with { Name = name, UnitPrice = unitPrice }, Now));

        error.Message.ShouldBe(message);
    }

    [Fact]
    public void CreateDraft_KeepsTheLineBreaksOfTheDescription()
    {
        var product = Product.CreateDraft(RedVelvet with { Description = "Massa vermelha.\r\n\tCom chocolate branco." }, Now);

        product.Description.ShouldBe("Massa vermelha.\r\n\tCom chocolate branco.");
    }

    [Fact]
    public void CreateDraft_WithANullCharacterInTheDescription_IsRefused()
    {
        var error = Should.Throw<DomainRuleException>(() => Product.CreateDraft(RedVelvet with { Description = "Massa\0vermelha" }, Now));

        error.Message.ShouldBe("A descrição tem caracteres inválidos.");
    }

    [Fact]
    public void CreateDraft_WithDescriptionTooLong_IsRefused()
    {
        var tooLongDescription = new string('a', Product.DescriptionMaxLength + 1);

        var error = Should.Throw<DomainRuleException>(() => Product.CreateDraft(RedVelvet with { Description = tooLongDescription }, Now));

        error.Message.ShouldBe("Use no máximo 1000 caracteres na descrição.");
    }

    [Fact]
    public void Update_WithInvalidPrice_ChangesNothing()
    {
        var product = Product.CreateDraft(RedVelvet, Now);

        Should.Throw<DomainRuleException>(() => product.Update(RedVelvet with { Name = "Outro nome", UnitPrice = 0 }, Now));

        product.Name.ShouldBe("Cookie Red Velvet");
    }

    [Theory]
    [InlineData(ProductStatus.Draft, ProductStatus.Active)]
    [InlineData(ProductStatus.Draft, ProductStatus.Inactive)]
    [InlineData(ProductStatus.Draft, ProductStatus.Discontinued)]
    [InlineData(ProductStatus.Active, ProductStatus.Inactive)]
    [InlineData(ProductStatus.Inactive, ProductStatus.Active)]
    [InlineData(ProductStatus.Active, ProductStatus.Discontinued)]
    [InlineData(ProductStatus.Discontinued, ProductStatus.Active)]
    public void ChangeStatus_ToAPublishedStatus_IsAllowed_RN01(ProductStatus from, ProductStatus to)
    {
        var product = ProductWithStatus(from);

        product.ChangeStatus(to, Now);

        product.Status.ShouldBe(to);
    }

    [Theory]
    [InlineData(ProductStatus.Active)]
    [InlineData(ProductStatus.Inactive)]
    [InlineData(ProductStatus.Discontinued)]
    public void ChangeStatus_FromPublishedToDraft_IsRefused_RN01(ProductStatus published)
    {
        var product = ProductWithStatus(published);

        var error = Should.Throw<DomainRuleException>(() => product.ChangeStatus(ProductStatus.Draft, Now));

        error.Message.ShouldBe("Um produto que já saiu do rascunho não volta a ele.");
    }

    [Theory]
    [InlineData(ProductStatus.Active, false, true)]
    [InlineData(ProductStatus.Active, true, false)]
    [InlineData(ProductStatus.Draft, false, false)]
    [InlineData(ProductStatus.Inactive, false, false)]
    [InlineData(ProductStatus.Discontinued, false, false)]
    public void IsSoldOut_WithoutStock_IsOnlyForActiveProductsThatUseStock_RN02(ProductStatus status, bool isMadeToOrder, bool expected)
    {
        var product = ProductWithStatus(status, isMadeToOrder);

        product.IsSoldOut.ShouldBe(expected);
    }

    [Fact]
    public void CreateProductionMovement_AddsTheUnits_RN23()
    {
        var product = Product.CreateDraft(RedVelvet, Now);

        var movement = product.CreateProductionMovement(24, Owner);

        movement.QuantityChange.ShouldBe(24);
        movement.Reason.ShouldBe(StockMovementReason.Production);
        movement.CreatedBy.ShouldBe(Owner);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    [InlineData(StockMovement.MaxQuantity + 1)]
    public void CreateProductionMovement_WithQuantityOutsideTheLimits_IsRefused(int quantity)
    {
        var product = Product.CreateDraft(RedVelvet, Now);

        Should.Throw<DomainRuleException>(() => product.CreateProductionMovement(quantity, Owner));
    }

    [Fact]
    public void CreateProductionMovement_OfAMadeToOrderProduct_IsRefused_RN21()
    {
        var product = Product.CreateDraft(RedVelvet with { IsMadeToOrder = true }, Now);

        var error = Should.Throw<DomainRuleException>(() => product.CreateProductionMovement(10, Owner));

        error.Message.ShouldBe("\"Cookie Red Velvet\" é sob encomenda e não usa estoque.");
    }

    [Fact]
    public void CreateAdjustmentMovement_OfAMadeToOrderProduct_IsRefused_RN21()
    {
        var product = Product.CreateDraft(RedVelvet with { IsMadeToOrder = true }, Now);

        var error = Should.Throw<DomainRuleException>(() => product.CreateAdjustmentMovement(10, notes: null, Owner));

        error.Message.ShouldBe("\"Cookie Red Velvet\" é sob encomenda e não usa estoque.");
    }

    [Fact]
    public void CreateAdjustmentMovement_BelowZero_ExplainsTheCurrentStock_RN23()
    {
        var product = Product.CreateDraft(RedVelvet, Now);

        var error = Should.Throw<DomainRuleException>(() => product.CreateAdjustmentMovement(-2, notes: null, Owner));

        error.Message.ShouldBe("O estoque atual é 0: não dá para tirar 2.");
    }

    [Theory]
    [InlineData(0, "Informe quanto entra ou sai do estoque.")]
    [InlineData(StockMovement.MaxQuantity + 1, "Use no máximo 10000 unidades por lançamento.")]
    public void CreateAdjustmentMovement_WithInvalidQuantity_ExplainsWhatIsWrong_RN23(int quantityChange, string message)
    {
        var product = Product.CreateDraft(RedVelvet, Now);

        var error = Should.Throw<DomainRuleException>(() => product.CreateAdjustmentMovement(quantityChange, notes: null, Owner));

        error.Message.ShouldBe(message);
    }

    [Fact]
    public void CreateAdjustmentMovement_WithNotesTooLong_IsRefused()
    {
        var product = Product.CreateDraft(RedVelvet, Now);
        var tooLongNotes = new string('a', StockMovement.NotesMaxLength + 1);

        var error = Should.Throw<DomainRuleException>(() => product.CreateAdjustmentMovement(3, tooLongNotes, Owner));

        error.Message.ShouldBe("Use no máximo 200 caracteres na observação.");
    }

    [Fact]
    public void CreateAdjustmentMovement_WithANullCharacterInTheNotes_IsRefused()
    {
        var product = Product.CreateDraft(RedVelvet, Now);

        var error = Should.Throw<DomainRuleException>(() => product.CreateAdjustmentMovement(3, "Recon\0tagem", Owner));

        error.Message.ShouldBe("A observação tem caracteres inválidos.");
    }

    [Fact]
    public void CreateAdjustmentMovement_KeepsTheTrimmedNotes()
    {
        var product = Product.CreateDraft(RedVelvet, Now);

        var movement = product.CreateAdjustmentMovement(3, "  Recontagem  ", Owner);

        movement.Reason.ShouldBe(StockMovementReason.Adjustment);
        movement.Notes.ShouldBe("Recontagem");
    }

    private static Product ProductWithStatus(ProductStatus status, bool isMadeToOrder = false)
    {
        var product = Product.CreateDraft(RedVelvet with { IsMadeToOrder = isMadeToOrder }, Now);
        product.ChangeStatus(status, Now);
        return product;
    }
}
