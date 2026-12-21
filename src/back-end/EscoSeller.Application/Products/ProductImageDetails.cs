using EscoSeller.Domain.Products;

namespace EscoSeller.Application.Products;

public sealed record ProductImageDetails(Guid Id, string Url)
{
    public static IReadOnlyList<ProductImageDetails> ListFrom(Product product, IProductImageStorage storage) =>
        product.Images
            .OrderBy(image => image.SortOrder)
            .Select(image => new ProductImageDetails(image.Id, storage.PublicUrlOf(image.StoragePath)))
            .ToList();
}
