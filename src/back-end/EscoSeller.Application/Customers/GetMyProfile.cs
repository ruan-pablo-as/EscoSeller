using EscoSeller.Application.Access;

namespace EscoSeller.Application.Customers;

public sealed class GetMyProfile(ICustomerRepository customers, IUserAccessReader userAccess)
{
    /// <returns>Null when the login has no customer (for example, the sign-up trigger failed, D-58).</returns>
    public async Task<MyProfile?> ExecuteAsync(Guid authUserId, CancellationToken cancellationToken)
    {
        var customer = await customers.FindByAuthUserIdAsync(authUserId, cancellationToken);
        if (customer is null)
        {
            return null;
        }

        var access = await userAccess.ReadAsync(authUserId, cancellationToken);
        return new MyProfile(customer.FullName, customer.Email, customer.Phone, access.IsOwner, customer.IsAwaitingLinkReview);
    }
}
