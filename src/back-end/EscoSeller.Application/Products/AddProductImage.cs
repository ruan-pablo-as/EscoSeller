using EscoSeller.Domain;
using EscoSeller.Domain.Products;

namespace EscoSeller.Application.Products;

public sealed class AddProductImage(
    IProductRepository products,
    IProductImageConverter converter,
    IProductImageStorage storage,
    GetProduct getProduct)
{
    private const int ReadBufferBytes = 81_920;

    public async Task<ProductDetails?> ExecuteAsync(Guid productId, Stream upload, CancellationToken cancellationToken)
    {
        var product = await products.FindAsync(productId, cancellationToken);
        if (product is null)
        {
            return null;
        }

        var storagePath = ProductImageFile.NewStoragePath(productId);
        product.AddImage(storagePath);

        var file = await ReadUpToTheLimitAsync(upload, cancellationToken)
            ?? throw new DomainRuleException("Envie uma foto de até 5 MB.");
        var webp = converter.ConvertToWebp(file)
            ?? throw new DomainRuleException("Não deu para abrir a foto. Envie um arquivo JPG, PNG ou WebP.");

        await storage.SaveAsync(storagePath, webp, cancellationToken);
        if (!await TrySaveImageOrDeleteItsFileAsync(product, storagePath, cancellationToken))
        {
            throw new ConcurrentChangeException();
        }

        return await getProduct.ExecuteAsync(productId, cancellationToken);
    }

    private async Task<bool> TrySaveImageOrDeleteItsFileAsync(Product product, string storagePath, CancellationToken cancellationToken)
    {
        bool saved;
        try
        {
            saved = await products.TrySaveImagesAsync(product, cancellationToken);
        }
        catch
        {
            await storage.DeleteAsync([storagePath], CancellationToken.None);
            throw;
        }

        if (!saved)
        {
            await storage.DeleteAsync([storagePath], CancellationToken.None);
        }

        return saved;
    }

    private static async Task<byte[]?> ReadUpToTheLimitAsync(Stream upload, CancellationToken cancellationToken)
    {
        using var file = new MemoryStream();
        var buffer = new byte[ReadBufferBytes];
        int bytesRead;
        while ((bytesRead = await upload.ReadAsync(buffer, cancellationToken)) > 0)
        {
            if (file.Length + bytesRead > ProductImageFile.MaxUploadBytes)
            {
                return null;
            }

            file.Write(buffer, 0, bytesRead);
        }

        return file.ToArray();
    }
}
