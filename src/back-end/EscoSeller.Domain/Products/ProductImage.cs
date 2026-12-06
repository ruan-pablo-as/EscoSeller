namespace EscoSeller.Domain.Products;

public sealed class ProductImage
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public string StoragePath { get; private set; } = string.Empty;

    /// <summary>The image with position 0 is the cover.</summary>
    public int SortOrder { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    private ProductImage()
    {
    }
}
