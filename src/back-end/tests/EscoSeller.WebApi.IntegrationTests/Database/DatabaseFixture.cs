using EscoSeller.Infra.Data;
using EscoSeller.Infra.Data.Migrations;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Testcontainers.PostgreSql;

namespace EscoSeller.WebApi.IntegrationTests.Database;

/// <summary>
/// One PostgreSQL container (same major version as Supabase) shared by all database tests.
/// It receives the Supabase stub and then every EF Core migration, exactly like production.
/// </summary>
public sealed class DatabaseFixture : IAsyncLifetime
{
    private const string PostgresImage = "postgres:17-alpine";

    // Only for the throwaway test container. In Supabase the owner sets the real password (docs/08).
    private const string ApiRoleTestPassword = "api-role-test-password";

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder(PostgresImage).Build();

    public string ConnectionString => _container.GetConnectionString();

    /// <summary>Connects as the API's own database user, with only the privileges it has in production.</summary>
    public string ApiConnectionString => new NpgsqlConnectionStringBuilder(ConnectionString)
    {
        Username = ApiDatabaseRole.RoleName,
        Password = ApiRoleTestPassword,
    }.ConnectionString;

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync(TestContext.Current.CancellationToken);
        await ExecuteAndCommitAsync(SupabaseStub.Sql);

        await using var context = CreateContext();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        await ExecuteAndCommitAsync($"alter role {ApiDatabaseRole.RoleName} with login password '{ApiRoleTestPassword}'");
    }

    public EscoSellerDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<EscoSellerDbContext>();
        EscoSellerDbContext.Configure(options, ConnectionString);
        return new EscoSellerDbContext(options.Options);
    }

    /// <summary>A connection whose changes are undone at the end of the test, so tests never see each other's data.</summary>
    public async Task<TestDatabaseScope> BeginRolledBackScopeAsync()
    {
        var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        var transaction = await connection.BeginTransactionAsync(TestContext.Current.CancellationToken);
        return new TestDatabaseScope(connection, transaction);
    }

    public async ValueTask DisposeAsync() => await _container.DisposeAsync();

    /// <summary>For data that other connections (such as EF Core) must see. Keep it consistent: it is never undone.</summary>
    public async Task ExecuteAndCommitAsync(string sql, params NpgsqlParameter[] parameters)
    {
        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        await command.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
    }
}

/// <summary>Database tests run one at a time, sharing the same container.</summary>
[CollectionDefinition(nameof(DatabaseTestsGroup))]
public sealed class DatabaseTestsGroup : ICollectionFixture<DatabaseFixture>;
