using EscoSeller.Domain.Products;

namespace EscoSeller.Application.Products;

/// <summary>A line of the product list of the owner panel (ADM-01).</summary>
public sealed record ProductSummary(
    Guid Id,
    string Code,
    string Name,
    decimal UnitPrice,
    int StockQuantity,
    bool IsMadeToOrder,
    ProductStatus Status,
    bool IsSoldOut)
{
    public static ProductSummary From(Product product) => new(
        product.Id,
        product.Code,
        product.Name,
        product.UnitPrice,
        product.StockQuantity,
        product.IsMadeToOrder,
        product.Status,
        product.IsSoldOut);
}
