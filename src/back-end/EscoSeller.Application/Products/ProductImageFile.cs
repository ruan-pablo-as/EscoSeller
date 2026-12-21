namespace EscoSeller.Application.Products;

public static class ProductImageFile
{
    public const int MaxUploadBytes = 5 * 1024 * 1024;
    public const int MaxSidePixels = 800;
    public const string ContentType = "image/webp";

    public static string NewStoragePath(Guid productId) => $"{productId}/{Guid.NewGuid():N}.webp";
}
