using System.Net.Http.Headers;
using EscoSeller.Application.Products;
using EscoSeller.Infra.Artifacts.Images;
using EscoSeller.Infra.ExternalServices.Storage;

namespace EscoSeller.WebApi.Configuration;

public static class ProductImagesSetup
{
    public static IServiceCollection AddProductImages(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var projectUrl = configuration["Supabase:Url"]?.TrimEnd('/') ?? string.Empty;
        var secretKey = configuration["Supabase:SecretKey"];
        if (environment.IsProduction() && string.IsNullOrWhiteSpace(secretKey))
        {
            throw new InvalidOperationException("Defina a variável Supabase__SecretKey (docs/08).");
        }

        services.AddSingleton<IProductImageConverter, SkiaProductImageConverter>();
        services.AddSingleton(new SupabaseStorageSettings(projectUrl));
        services.AddHttpClient<IProductImageStorage, SupabaseProductImageStorage>(client =>
        {
            if (projectUrl.Length > 0)
            {
                client.BaseAddress = new Uri($"{projectUrl}/storage/v1/");
            }

            if (!string.IsNullOrWhiteSpace(secretKey))
            {
                client.DefaultRequestHeaders.Add("apikey", secretKey);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", secretKey);
            }
        })
        .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false });

        return services;
    }
}
