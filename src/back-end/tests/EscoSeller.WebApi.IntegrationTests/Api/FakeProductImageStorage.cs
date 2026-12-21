using System.Collections.Concurrent;
using EscoSeller.Application.Products;

namespace EscoSeller.WebApi.IntegrationTests.Api;

/// <summary>The photo bucket in memory: tests never reach the real Supabase Storage.</summary>
public sealed class FakeProductImageStorage : IProductImageStorage
{
    private readonly ConcurrentDictionary<string, byte[]> _files = new();

    public IReadOnlyDictionary<string, byte[]> Files => _files;

    public Task SaveAsync(string storagePath, byte[] webp, CancellationToken cancellationToken)
    {
        _files[storagePath] = webp;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(IReadOnlyCollection<string> storagePaths, CancellationToken cancellationToken)
    {
        foreach (var storagePath in storagePaths)
        {
            _files.TryRemove(storagePath, out _);
        }

        return Task.CompletedTask;
    }

    public string PublicUrlOf(string storagePath) => $"https://photos.test/{storagePath}";

    public byte[] FileAt(string publicUrl) => _files[publicUrl.Replace("https://photos.test/", "", StringComparison.Ordinal)];
}
