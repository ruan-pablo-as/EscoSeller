using Npgsql;

namespace EscoSeller.WebApi.IntegrationTests.Database;

/// <summary>Runs SQL inside a transaction that is rolled back when the test ends.</summary>
public sealed class TestDatabaseScope(NpgsqlConnection connection, NpgsqlTransaction transaction) : IAsyncDisposable
{
    private static readonly string ScriptsFolder = Path.Combine(AppContext.BaseDirectory, "Database", "Scripts");

    public async Task ExecuteAsync(string sql, params NpgsqlParameter[] parameters)
    {
        await using var command = CreateCommand(sql, parameters);
        await command.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
    }

    public async Task<T> QuerySingleAsync<T>(string sql, params NpgsqlParameter[] parameters)
    {
        await using var command = CreateCommand(sql, parameters);
        var value = await command.ExecuteScalarAsync(TestContext.Current.CancellationToken);
        return value is T typedValue
            ? typedValue
            : throw new InvalidOperationException($"Expected a {typeof(T).Name} but the query returned \"{value}\".");
    }

    public async Task<IReadOnlyList<T>> QueryAsync<T>(string sql, Func<NpgsqlDataReader, T> readRow, params NpgsqlParameter[] parameters)
    {
        await using var command = CreateCommand(sql, parameters);
        await using var reader = await command.ExecuteReaderAsync(TestContext.Current.CancellationToken);

        var rows = new List<T>();
        while (await reader.ReadAsync(TestContext.Current.CancellationToken))
        {
            rows.Add(readRow(reader));
        }

        return rows;
    }

    public async Task<int> CountRowsAsync(string sql, params NpgsqlParameter[] parameters)
    {
        await using var command = CreateCommand(sql, parameters);
        await using var reader = await command.ExecuteReaderAsync(TestContext.Current.CancellationToken);

        var rows = 0;
        while (await reader.ReadAsync(TestContext.Current.CancellationToken))
        {
            rows++;
        }

        return rows;
    }

    /// <summary>Runs one of the files in src/back-end/database (e.g. "seed-development.sql").</summary>
    public async Task<int> CountRowsOfScriptAsync(string fileName) =>
        await CountRowsAsync(await ReadScriptAsync(fileName));

    public async Task RunScriptAsync(string fileName) =>
        await ExecuteAsync(await ReadScriptAsync(fileName));

    public async ValueTask DisposeAsync()
    {
        await transaction.RollbackAsync();
        await transaction.DisposeAsync();
        await connection.DisposeAsync();
    }

    private static Task<string> ReadScriptAsync(string fileName) =>
        File.ReadAllTextAsync(Path.Combine(ScriptsFolder, fileName), TestContext.Current.CancellationToken);

    private NpgsqlCommand CreateCommand(string sql, NpgsqlParameter[] parameters)
    {
        var command = new NpgsqlCommand(sql, connection, transaction);
        command.Parameters.AddRange(parameters);
        return command;
    }
}
