using EscoSeller.Application.Access;
using Microsoft.EntityFrameworkCore;

namespace EscoSeller.Infra.Data.Repositories;

/// <summary>
/// Registered once per request: the authorization policy and the use case of the same request share one read,
/// and the next request reads again, so a change made by the owner applies right away.
/// </summary>
internal sealed class UserAccessReader(EscoSellerDbContext database) : IUserAccessReader
{
    private Guid? _lastAuthUserId;
    private UserAccess? _lastAccess;

    public async Task<UserAccess> ReadAsync(Guid authUserId, CancellationToken cancellationToken)
    {
        if (_lastAccess is not null && _lastAuthUserId == authUserId)
        {
            return _lastAccess;
        }

        var customerId = await database.Customers
            .Where(customer => customer.AuthUserId == authUserId)
            .Where(customer => customer.AnonymizedAt == null)
            .Select(customer => (Guid?)customer.Id)
            .SingleOrDefaultAsync(cancellationToken);

        var ownerUserId = await database.StoreSettings
            .Select(settings => settings.OwnerUserId)
            .SingleOrDefaultAsync(cancellationToken);

        _lastAuthUserId = authUserId;
        _lastAccess = new UserAccess(customerId, IsOwner: ownerUserId == authUserId);
        return _lastAccess;
    }
}
