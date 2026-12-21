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
    bool IsSoldOut,
    string? CoverImageUrl)
{
    public static ProductSummary From(Product product, IProductImageStorage storage) => new(
        product.Id,
        product.Code,
        product.Name,
        product.UnitPrice,
        product.StockQuantity,
        product.IsMadeToOrder,
        product.Status,
        product.IsSoldOut,
        CoverImageUrlOf(product, storage));

    private static string? CoverImageUrlOf(Product product, IProductImageStorage storage)
    {
        var cover = product.Images.FirstOrDefault(image => image.IsCover);
        return cover is null ? null : storage.PublicUrlOf(cover.StoragePath);
    }
}
