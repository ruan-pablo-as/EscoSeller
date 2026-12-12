using EscoSeller.Infra.Data;
using Npgsql;

namespace EscoSeller.WebApi.Configuration;

/// <summary>
/// Connection to the Supabase database with the API's own user (docs/08). TLS is always verified in production:
/// the server certificate must be signed by the Supabase root certificate shipped with the API.
/// </summary>
public static class DatabaseSetup
{
    private static readonly string SupabaseRootCertificate =
        Path.Combine(AppContext.BaseDirectory, "Certificates", "supabase-root-2021-ca.crt");

    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        if (environment.IsProduction())
        {
            // Reading it once here makes a missing or unsafe connection string stop the API at startup, not at the first request.
            _ = ReadConnectionString(configuration, environment);
        }

        return services.AddInfraData(() => ReadConnectionString(configuration, environment));
    }

    // Outside production a missing connection string is not an error until a query runs: tests of the health check
    // and of CORS never touch the database.
    private static string ReadConnectionString(IConfiguration configuration, IHostEnvironment environment)
    {
        var configured = configuration.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(configured))
        {
            if (environment.IsProduction())
            {
                throw new InvalidOperationException("Defina a variável ConnectionStrings__Default (docs/08).");
            }

            return string.Empty;
        }

        var connection = new NpgsqlConnectionStringBuilder(configured);
        var isTlsVerified = connection.SslMode == SslMode.VerifyFull;
        if (environment.IsProduction() && !isTlsVerified)
        {
            throw new InvalidOperationException("Em produção, a conexão com o banco precisa de SSL Mode=VerifyFull (docs/08).");
        }

        if (isTlsVerified && string.IsNullOrWhiteSpace(connection.RootCertificate))
        {
            connection.RootCertificate = SupabaseRootCertificate;
        }

        return connection.ConnectionString;
    }
}
