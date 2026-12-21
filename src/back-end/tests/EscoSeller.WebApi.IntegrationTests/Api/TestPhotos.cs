using SkiaSharp;

namespace EscoSeller.WebApi.IntegrationTests.Api;

public static class TestPhotos
{
    public static byte[] Png(int width = 40, int height = 30) => Encode(TwoColors(width, height), SKEncodedImageFormat.Png);

    /// <summary>
    /// A JPEG as a phone saves it: the pixels as the sensor read them, red in the top left quarter and blue elsewhere,
    /// and the EXIF orientation (1 to 8) that says how to turn or flip them to show the photo.
    /// </summary>
    public static byte[] JpegWithOrientation(ushort orientation, int width, int height)
    {
        var jpeg = Encode(RedTopLeftQuarter(width, height), SKEncodedImageFormat.Jpeg);
        const ushort OrientationTag = 0x0112;
        const ushort ShortType = 3;

        using var exif = new MemoryStream();
        using (var writer = new BinaryWriter(exif))
        {
            writer.Write("Exif\0\0"u8);
            writer.Write("II"u8);
            writer.Write((ushort)42);
            writer.Write(8u);
            writer.Write((ushort)1);
            writer.Write(OrientationTag);
            writer.Write(ShortType);
            writer.Write(1u);
            writer.Write((uint)orientation);
            writer.Write(0u);
        }

        var exifBytes = exif.ToArray();
        var segmentLength = exifBytes.Length + 2;
        byte[] app1Header = [0xFF, 0xE1, (byte)(segmentLength >> 8), (byte)segmentLength];
        return [.. jpeg[..2], .. app1Header, .. exifBytes, .. jpeg[2..]];
    }

    public static SKBitmap Decode(byte[] file) => SKBitmap.Decode(file) ?? throw new InvalidOperationException("Not an image.");

    private static SKBitmap TwoColors(int width, int height)
    {
        var bitmap = new SKBitmap(width, height);
        using var canvas = new SKCanvas(bitmap);
        using var red = new SKPaint { Color = SKColors.Red };
        using var blue = new SKPaint { Color = SKColors.Blue };
        canvas.DrawRect(0, 0, width / 2f, height, red);
        canvas.DrawRect(width / 2f, 0, width / 2f, height, blue);
        return bitmap;
    }

    private static SKBitmap RedTopLeftQuarter(int width, int height)
    {
        var bitmap = new SKBitmap(width, height);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.Blue);
        using var red = new SKPaint { Color = SKColors.Red };
        canvas.DrawRect(0, 0, width / 2f, height / 2f, red);
        return bitmap;
    }

    private static byte[] Encode(SKBitmap bitmap, SKEncodedImageFormat format)
    {
        using (bitmap)
        {
            using var data = bitmap.Encode(format, 90);
            return data.ToArray();
        }
    }
}
