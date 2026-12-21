using EscoSeller.Application.Products;
using SkiaSharp;

namespace EscoSeller.Infra.Artifacts.Images;

public sealed class SkiaProductImageConverter : IProductImageConverter
{
    private const int WebpQuality = 82;

    // Decoded at twice the final size, so the last shrink can smooth the edges.
    private const float DecodedSizeMultiplier = 2f;

    // Checked against the size the file declares, before anything is decoded: a progressive JPEG is held whole in memory
    // at about 3 bytes per pixel and a lossless WebP at 4, even when decoded shrunk. The free Render instance has 512 MB,
    // so a tiny file declaring a huge image would take the API down. Phone photos have up to 50 megapixels.
    private const long MaxJpegPixels = 50_000_000;
    private const long MaxPngOrWebpPixels = 25_000_000;

    private static readonly SKEncodedImageFormat[] AcceptedFormats =
        [SKEncodedImageFormat.Jpeg, SKEncodedImageFormat.Png, SKEncodedImageFormat.Webp];

    // Two uploads at the same time would add up their memory.
    private readonly Lock _oneConversionAtATime = new();

    public byte[]? ConvertToWebp(byte[] upload)
    {
        lock (_oneConversionAtATime)
        {
            return DecodeAndEncode(upload);
        }
    }

    private static byte[]? DecodeAndEncode(byte[] upload)
    {
        using var data = SKData.CreateCopy(upload);
        using var codec = SKCodec.Create(data);
        if (codec is null || !AcceptedFormats.Contains(codec.EncodedFormat) || IsTooBigToOpen(codec))
        {
            return null;
        }

        using var decoded = Decode(codec);
        if (decoded is null)
        {
            return null;
        }

        using var upright = DrawUprightAndShrunk(decoded, codec.EncodedOrigin);
        using var webp = upright.Encode(SKEncodedImageFormat.Webp, WebpQuality);
        return webp?.ToArray();
    }

    private static SKBitmap? Decode(SKCodec codec)
    {
        var longestSide = Math.Max(codec.Info.Width, codec.Info.Height);
        var scale = Math.Min(1f, DecodedSizeMultiplier * ProductImageFile.MaxSidePixels / longestSide);
        var decodedSize = codec.GetScaledDimensions(scale);
        var info = new SKImageInfo(decodedSize.Width, decodedSize.Height, SKColorType.Rgba8888, SKAlphaType.Premul, SKColorSpace.CreateSrgb());
        var bitmap = new SKBitmap(info);
        if (codec.GetPixels(info, bitmap.GetPixels()) != SKCodecResult.Success)
        {
            bitmap.Dispose();
            return null;
        }

        return bitmap;
    }

    private static bool IsTooBigToOpen(SKCodec codec)
    {
        var maxPixels = codec.EncodedFormat == SKEncodedImageFormat.Jpeg ? MaxJpegPixels : MaxPngOrWebpPixels;
        return (long)codec.Info.Width * codec.Info.Height > maxPixels;
    }

    private static SKBitmap DrawUprightAndShrunk(SKBitmap decoded, SKEncodedOrigin origin)
    {
        var isSideways = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
        var (uprightWidth, uprightHeight) = isSideways ? (decoded.Height, decoded.Width) : (decoded.Width, decoded.Height);
        var scale = Math.Min(1f, (float)ProductImageFile.MaxSidePixels / Math.Max(uprightWidth, uprightHeight));
        var width = Math.Max(1, (int)Math.Round(uprightWidth * scale));
        var height = Math.Max(1, (int)Math.Round(uprightHeight * scale));

        var result = new SKBitmap(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul));
        using var canvas = new SKCanvas(result);
        canvas.Clear(SKColors.Transparent);
        canvas.SetMatrix(SKMatrix.CreateScale((float)width / uprightWidth, (float)height / uprightHeight)
            .PreConcat(UprightTransform(origin, decoded.Width, decoded.Height)));
        using var image = SKImage.FromBitmap(decoded);
        canvas.DrawImage(image, 0, 0, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
        return result;
    }

    private static SKMatrix UprightTransform(SKEncodedOrigin origin, int width, int height) => origin switch
    {
        SKEncodedOrigin.TopRight => new SKMatrix(-1, 0, width, 0, 1, 0, 0, 0, 1),
        SKEncodedOrigin.BottomRight => new SKMatrix(-1, 0, width, 0, -1, height, 0, 0, 1),
        SKEncodedOrigin.BottomLeft => new SKMatrix(1, 0, 0, 0, -1, height, 0, 0, 1),
        SKEncodedOrigin.LeftTop => new SKMatrix(0, 1, 0, 1, 0, 0, 0, 0, 1),
        SKEncodedOrigin.RightTop => new SKMatrix(0, -1, height, 1, 0, 0, 0, 0, 1),
        SKEncodedOrigin.RightBottom => new SKMatrix(0, -1, height, -1, 0, width, 0, 0, 1),
        SKEncodedOrigin.LeftBottom => new SKMatrix(0, 1, 0, -1, 0, width, 0, 0, 1),
        _ => SKMatrix.Identity,
    };
}
