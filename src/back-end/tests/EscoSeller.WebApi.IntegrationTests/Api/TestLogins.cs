using EscoSeller.WebApi.IntegrationTests.Database;
using Npgsql;

namespace EscoSeller.WebApi.IntegrationTests.Api;

/// <summary>
/// Creates logins the way Supabase does: a confirmed row in auth.users, whose trigger creates the customer (docs/04).
/// The data is committed, because the API reads it through its own connection; every login has new ids and e-mail.
/// </summary>
internal static class TestLogins
{
    public static async Task<Guid> CreateConfirmedAsync(DatabaseFixture database, string fullName, string phone)
    {
        var authUserId = Guid.NewGuid();
        await database.ExecuteAndCommitAsync(
            """
            insert into auth.users (id, email, email_confirmed_at, raw_user_meta_data)
            values (@id, @email, now(), jsonb_build_object('full_name', @fullName::text, 'phone', @phone::text))
            """,
            new NpgsqlParameter("id", authUserId),
            new NpgsqlParameter("email", $"{authUserId:N}@example.test"),
            new NpgsqlParameter("fullName", fullName),
            new NpgsqlParameter("phone", phone));
        return authUserId;
    }

    /// <summary>Makes the login the owner until the returned object is disposed.</summary>
    public static async Task<IAsyncDisposable> MakeOwnerAsync(DatabaseFixture database, Guid authUserId)
    {
        await SetOwnerAsync(database, authUserId);
        return new OwnerReset(database);
    }

    private static Task SetOwnerAsync(DatabaseFixture database, Guid? authUserId) =>
        database.ExecuteAndCommitAsync(
            "update store_settings set owner_user_id = @owner",
            new NpgsqlParameter("owner", (object?)authUserId ?? DBNull.Value));

    private sealed class OwnerReset(DatabaseFixture database) : IAsyncDisposable
    {
        public async ValueTask DisposeAsync() => await SetOwnerAsync(database, null);
    }
}
