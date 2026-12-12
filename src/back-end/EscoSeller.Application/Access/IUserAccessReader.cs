namespace EscoSeller.Application.Access;

public interface IUserAccessReader
{
    /// <param name="authUserId">The "sub" of the Supabase token.</param>
    Task<UserAccess> ReadAsync(Guid authUserId, CancellationToken cancellationToken);
}
