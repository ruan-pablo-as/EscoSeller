using EscoSeller.Domain.Products;

namespace EscoSeller.Application.Products;

/// <summary>The product page of the owner panel (ADM-01).</summary>
/// <param name="UpdatedAt">Goes back as ExpectedUpdatedAt when the product is saved (docs/05).</param>
/// <param name="CanBeDeleted">When false, removing the product discontinues it instead (RN-03).</param>
public sealed record ProductDetails(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    decimal UnitPrice,
    int StockQuantity,
    bool IsMadeToOrder,
    ProductStatus Status,
    bool IsSoldOut,
    DateTimeOffset UpdatedAt,
    bool CanBeDeleted,
    IReadOnlyList<ProductImageDetails> Images)
{
    public static ProductDetails From(Product product, bool canBeDeleted, IProductImageStorage storage) => new(
        product.Id,
        product.Code,
        product.Name,
        product.Description,
        product.UnitPrice,
        product.StockQuantity,
        product.IsMadeToOrder,
        product.Status,
        product.IsSoldOut,
        product.UpdatedAt,
        canBeDeleted,
        ProductImageDetails.ListFrom(product, storage));
}
