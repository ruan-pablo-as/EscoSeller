namespace EscoSeller.Application.Products;

public interface IProductImageStorage
{
    Task SaveAsync(string storagePath, byte[] webp, CancellationToken cancellationToken);

    /// <summary>Never throws: a file left behind only takes space, and the product no longer points to it.</summary>
    Task DeleteAsync(IReadOnlyCollection<string> storagePaths, CancellationToken cancellationToken);

    string PublicUrlOf(string storagePath);
}
