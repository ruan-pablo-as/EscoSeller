namespace EscoSeller.Application.Access;

/// <summary>
/// What a login can do, read from the database on every request, never from the token claims (docs/05).
/// The owner is usually also a customer (D-64).
/// </summary>
public sealed record UserAccess(Guid? CustomerId, bool IsOwner)
{
    public bool IsCustomer => CustomerId is not null;
}
