using EscoSeller.Application.Customers;
using EscoSeller.Domain.Customers;
using Microsoft.EntityFrameworkCore;

namespace EscoSeller.Infra.Data.Repositories;

internal sealed class CustomerRepository(EscoSellerDbContext database) : ICustomerRepository
{
    public Task<Customer?> FindByAuthUserIdAsync(Guid authUserId, CancellationToken cancellationToken) =>
        database.Customers
            .Where(customer => customer.AuthUserId == authUserId)
            .Where(customer => customer.AnonymizedAt == null)
            .SingleOrDefaultAsync(cancellationToken);

    public Task<bool> IsPhoneOfAPreRegistrationAsync(string phone, CancellationToken cancellationToken) =>
        database.Customers
            .Where(customer => customer.AuthUserId == null)
            .Where(customer => customer.AnonymizedAt == null)
            .AnyAsync(customer => customer.Phone == phone, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => database.SaveChangesAsync(cancellationToken);
}
