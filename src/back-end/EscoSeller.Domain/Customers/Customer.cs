namespace EscoSeller.Domain.Customers;

/// <summary>A person who buys. May exist without a login (AuthUserId empty), e.g. registered by the owner (RN-22).</summary>
public sealed class Customer
{
    public Guid Id { get; private set; }
    public Guid? AuthUserId { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string? Phone { get; private set; }

    /// <summary>Negative = owes, zero = up to date, positive = available credit (RN-10).</summary>
    public decimal Balance { get; private set; }

    /// <summary>
    /// The phone of this new login matches a customer registered by the owner: no orders until the owner links the
    /// two or says they are different people (RN-22).
    /// </summary>
    public bool IsAwaitingLinkReview { get; private set; }

    public DateTimeOffset? AnonymizedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private Customer()
    {
    }
}
