namespace EscoSeller.Domain.Products;

public sealed class ProductImage
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public string StoragePath { get; private set; } = string.Empty;
    public int SortOrder { get; internal set; }
    public bool IsCover => SortOrder == 0;
    public DateTimeOffset CreatedAt { get; private set; }

    private ProductImage()
    {
    }

    internal ProductImage(Guid productId, string storagePath, int sortOrder)
    {
        Id = Guid.CreateVersion7();
        ProductId = productId;
        StoragePath = storagePath;
        SortOrder = sortOrder;
    }
}
