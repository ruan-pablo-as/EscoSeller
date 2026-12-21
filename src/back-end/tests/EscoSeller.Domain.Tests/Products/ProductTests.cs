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
    public void CreateRecountMovement_OfAMadeToOrderProduct_IsRefused_RN21()
    {
        var product = Product.CreateDraft(RedVelvet with { IsMadeToOrder = true }, Now);

        var error = Should.Throw<DomainRuleException>(() => product.CreateRecountMovement(10, notes: null, Owner));

        error.Message.ShouldBe("\"Cookie Red Velvet\" é sob encomenda e não usa estoque.");
    }

    [Fact]
    public void CreateRecountMovement_RecordsTheDifferenceToTheCurrentStock_RN23()
    {
        var product = Product.CreateDraft(RedVelvet, Now);

        var movement = product.CreateRecountMovement(7, notes: null, Owner);

        movement.QuantityChange.ShouldBe(7);
        movement.Reason.ShouldBe(StockMovementReason.Adjustment);
    }

    [Theory]
    [InlineData(-1, "A quantidade contada não pode ser negativa.")]
    [InlineData(0, "O estoque já é 0.")]
    [InlineData(StockMovement.MaxQuantity + 1, "Use no máximo 10000 unidades por lançamento.")]
    public void CreateRecountMovement_WithInvalidQuantity_ExplainsWhatIsWrong_RN23(int countedQuantity, string message)
    {
        var product = Product.CreateDraft(RedVelvet, Now);

        var error = Should.Throw<DomainRuleException>(() => product.CreateRecountMovement(countedQuantity, notes: null, Owner));

        error.Message.ShouldBe(message);
    }

    [Fact]
    public void CreateRecountMovement_WithNotesTooLong_IsRefused()
    {
        var product = Product.CreateDraft(RedVelvet, Now);
        var tooLongNotes = new string('a', StockMovement.NotesMaxLength + 1);

        var error = Should.Throw<DomainRuleException>(() => product.CreateRecountMovement(3, tooLongNotes, Owner));

        error.Message.ShouldBe("Use no máximo 200 caracteres na observação.");
    }

    [Fact]
    public void CreateRecountMovement_WithANullCharacterInTheNotes_IsRefused()
    {
        var product = Product.CreateDraft(RedVelvet, Now);

        var error = Should.Throw<DomainRuleException>(() => product.CreateRecountMovement(3, "Recon\0tagem", Owner));

        error.Message.ShouldBe("A observação tem caracteres inválidos.");
    }

    [Fact]
    public void CreateRecountMovement_KeepsTheTrimmedNotes()
    {
        var product = Product.CreateDraft(RedVelvet, Now);

        var movement = product.CreateRecountMovement(3, "  Recontagem  ", Owner);

        movement.Notes.ShouldBe("Recontagem");
    }

    [Theory]
    [InlineData(ProductStatus.Active)]
    [InlineData(ProductStatus.Inactive)]
    public void ChangeStatus_ToTheStorefrontWithoutPhotos_IsRefused_RN01(ProductStatus shownToCustomers)
    {
        var product = Product.CreateDraft(RedVelvet, Now);

        var error = Should.Throw<DomainRuleException>(() => product.ChangeStatus(shownToCustomers, Now));

        error.Message.ShouldBe("Envie ao menos uma foto antes de mostrar o produto na vitrine.");
        product.Status.ShouldBe(ProductStatus.Draft);
    }

    [Fact]
    public void ChangeStatus_ToDiscontinuedWithoutPhotos_IsAllowed_RN01()
    {
        var product = Product.CreateDraft(RedVelvet, Now);

        product.ChangeStatus(ProductStatus.Discontinued, Now);

        product.Status.ShouldBe(ProductStatus.Discontinued);
    }

    [Fact]
    public void AddImage_GoesAfterTheOthers_AndTheFirstIsTheCover_ADM02()
    {
        var product = ProductWithImages("a.webp", "b.webp");

        product.Images.Select(image => (image.StoragePath, image.SortOrder)).ShouldBe([("a.webp", 0), ("b.webp", 1)]);
        product.Images.Single(image => image.IsCover).StoragePath.ShouldBe("a.webp");
    }

    [Fact]
    public void AddImage_AfterTheLimit_IsRefused_ADM02()
    {
        var product = ProductWithImages("1.webp", "2.webp", "3.webp", "4.webp", "5.webp", "6.webp");

        var error = Should.Throw<DomainRuleException>(() => product.AddImage("7.webp"));

        error.Message.ShouldBe("Cada produto pode ter até 6 fotos. Exclua uma antes de enviar outra.");
        product.Images.Count.ShouldBe(Product.MaxImages);
    }

    [Fact]
    public void RemoveImage_TheCover_MakesTheNextOneTheCover_ADM02()
    {
        var product = ProductWithImages("a.webp", "b.webp", "c.webp");

        var removed = product.RemoveImage(product.Images[0].Id);

        removed.ShouldNotBeNull().StoragePath.ShouldBe("a.webp");
        product.Images.Select(image => (image.StoragePath, image.SortOrder)).ShouldBe([("b.webp", 0), ("c.webp", 1)]);
    }

    [Fact]
    public void RemoveImage_ThatIsNotThere_ChangesNothing()
    {
        var product = ProductWithImages("a.webp");

        product.RemoveImage(Guid.NewGuid()).ShouldBeNull();

        product.Images.Count.ShouldBe(1);
    }

    [Theory]
    [InlineData(ProductStatus.Active)]
    [InlineData(ProductStatus.Inactive)]
    public void RemoveImage_TheLastOneOfAProductOnTheStorefront_IsRefused_RN01(ProductStatus shownToCustomers)
    {
        var product = ProductWithStatus(shownToCustomers);

        var error = Should.Throw<DomainRuleException>(() => product.RemoveImage(product.Images[0].Id));

        error.Message.ShouldBe("O produto aparece na vitrine e precisa de ao menos uma foto. Envie outra antes de excluir esta.");
        product.Images.Count.ShouldBe(1);
    }

    [Theory]
    [InlineData(ProductStatus.Draft)]
    [InlineData(ProductStatus.Discontinued)]
    public void RemoveImage_TheLastOneOfAProductOffTheStorefront_IsAllowed(ProductStatus hiddenFromCustomers)
    {
        var product = ProductWithStatus(hiddenFromCustomers);

        product.RemoveImage(product.Images[0].Id);

        product.Images.ShouldBeEmpty();
    }

    [Fact]
    public void ReorderImages_PutsThemInTheGivenOrder_ADM02()
    {
        var product = ProductWithImages("a.webp", "b.webp", "c.webp");
        var (a, b, c) = (product.Images[0].Id, product.Images[1].Id, product.Images[2].Id);

        product.ReorderImages([c, a, b]);

        product.Images.Select(image => (image.StoragePath, image.SortOrder)).ShouldBe([("c.webp", 0), ("a.webp", 1), ("b.webp", 2)]);
    }

    [Theory]
    [InlineData("b a", true)]
    [InlineData("a", false)]
    [InlineData("a a", false)]
    [InlineData("a other", false)]
    public void HasExactlyTheImages_IsTrueOnlyForEveryImageOnce(string imagesSent, bool expected)
    {
        var product = ProductWithImages("a.webp", "b.webp");
        var idsByName = new Dictionary<string, Guid> { ["a"] = product.Images[0].Id, ["b"] = product.Images[1].Id, ["other"] = Guid.NewGuid() };

        product.HasExactlyTheImages([.. imagesSent.Split(' ').Select(name => idsByName[name])]).ShouldBe(expected);
    }

    [Fact]
    public void ReorderImages_WithAnImageTwice_Throws()
    {
        var product = ProductWithImages("a.webp", "b.webp");
        var a = product.Images[0].Id;

        Should.Throw<ArgumentException>(() => product.ReorderImages([a, a]));
    }

    private static Product ProductWithStatus(ProductStatus status, bool isMadeToOrder = false)
    {
        var product = Product.CreateDraft(RedVelvet with { IsMadeToOrder = isMadeToOrder }, Now);
        product.AddImage("capa.webp");
        product.ChangeStatus(status, Now);
        return product;
    }

    private static Product ProductWithImages(params string[] storagePaths)
    {
        var product = Product.CreateDraft(RedVelvet, Now);
        foreach (var storagePath in storagePaths)
        {
            product.AddImage(storagePath);
        }

        return product;
    }
}
