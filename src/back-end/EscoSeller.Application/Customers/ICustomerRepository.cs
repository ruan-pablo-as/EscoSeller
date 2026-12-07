using EscoSeller.Domain.Customers;

namespace EscoSeller.Application.Customers;

public interface ICustomerRepository
{
    /// <summary>The customer of a login, ignoring anonymized customers (RN-19).</summary>
    Task<Customer?> FindByAuthUserIdAsync(Guid authUserId, CancellationToken cancellationToken);

    /// <summary>A customer registered by the owner (no login, not anonymized) already has this phone (RN-22).</summary>
    Task<bool> IsPhoneOfAPreRegistrationAsync(string phone, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
