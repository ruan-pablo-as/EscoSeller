using System.Net.Http.Headers;
using System.Net.Http.Json;
using EscoSeller.Application.Products;
using Microsoft.Extensions.Logging;

namespace EscoSeller.Infra.ExternalServices.Storage;

public sealed partial class SupabaseProductImageStorage(
    HttpClient http,
    SupabaseStorageSettings settings,
    ILogger<SupabaseProductImageStorage> logger) : IProductImageStorage
{
    private const string BucketObjects = $"object/{SupabaseStorageSettings.ProductImagesBucket}";

    // A name is never used twice, so a photo never changes and could be kept for a year. But on the free plan deleting a
    // file does not clear the CDN copy: it is served until this age runs out, so a photo sent by mistake lasts one day.
    private static readonly CacheControlHeaderValue KeepForADay = new() { MaxAge = TimeSpan.FromDays(1) };

    public async Task SaveAsync(string storagePath, byte[] webp, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{BucketObjects}/{storagePath}")
        {
            Content = new ByteArrayContent(webp) { Headers = { ContentType = new MediaTypeHeaderValue(ProductImageFile.ContentType) } },
        };
        request.Headers.CacheControl = KeepForADay;
        request.Headers.Add("x-upsert", "false");

        using var response = await http.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Supabase Storage answered {(int)response.StatusCode} to the upload of a product photo.",
                inner: null,
                response.StatusCode);
        }
    }

    public async Task DeleteAsync(IReadOnlyCollection<string> storagePaths, CancellationToken cancellationToken)
    {
        if (storagePaths.Count == 0)
        {
            return;
        }

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Delete, BucketObjects)
            {
                Content = JsonContent.Create(new { prefixes = storagePaths }),
            };
            using var response = await http.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                LogDeleteRefused((int)response.StatusCode, storagePaths);
            }
        }
        catch (Exception error)
        {
            LogDeleteFailed(error, storagePaths);
        }
    }

    public string PublicUrlOf(string storagePath) =>
        $"{settings.ProjectUrl}/storage/v1/object/public/{SupabaseStorageSettings.ProductImagesBucket}/{storagePath}";

    [LoggerMessage(Level = LogLevel.Warning, Message = "Supabase Storage answered {StatusCode} when deleting the product photos {StoragePaths}.")]
    private partial void LogDeleteRefused(int statusCode, IReadOnlyCollection<string> storagePaths);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Could not reach Supabase Storage to delete the product photos {StoragePaths}.")]
    private partial void LogDeleteFailed(Exception error, IReadOnlyCollection<string> storagePaths);
}
