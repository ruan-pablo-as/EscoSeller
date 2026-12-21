using EscoSeller.Application.Products;
using EscoSeller.WebApi.IntegrationTests.Database;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace EscoSeller.WebApi.IntegrationTests.Api;

/// <summary>
/// The API in memory, connected to the test database as its own database user and trusting the keys of
/// <see cref="TestTokens"/> instead of the real Supabase project. Photos go to <see cref="ImageStorage"/>.
/// </summary>
public sealed class ApiFactory(DatabaseFixture database) : WebApplicationFactory<Program>
{
    public FakeProductImageStorage ImageStorage { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", database.ApiConnectionString);
        builder.UseSetting("Supabase:Url", TestTokens.SupabaseUrl);
        builder.ConfigureTestServices(services =>
        {
            services.Configure<JwtBearerOptions>(
                JwtBearerDefaults.AuthenticationScheme,
                options => options.Configuration = TestTokens.PublishedKeys());
            services.AddSingleton<IProductImageStorage>(ImageStorage);
        });
    }
}
