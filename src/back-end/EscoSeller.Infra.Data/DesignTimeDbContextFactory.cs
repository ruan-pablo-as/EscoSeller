using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EscoSeller.Infra.Data;

/// <summary>
/// Used only by the dotnet-ef tool. Creating a migration does not connect to the database;
/// applying one ("dotnet ef database update") reads the real connection string from ConnectionStrings__Default.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<EscoSellerDbContext>
{
    private const string LocalDatabaseWithoutCredentials = "Host=localhost;Database=escoseller";

    public EscoSellerDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Default") ?? LocalDatabaseWithoutCredentials;
        var options = new DbContextOptionsBuilder<EscoSellerDbContext>();
        EscoSellerDbContext.Configure(options, connectionString);
        return new EscoSellerDbContext(options.Options);
    }
}
