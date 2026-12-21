namespace EscoSeller.Domain.Customers;

/// <summary>A person who buys. May exist without a login (AuthUserId empty), e.g. registered by the owner (RN-22).</summary>
public sealed class Customer
{
    /// <summary>Same limit the sign-up trigger applies to the typed name (docs/04).</summary>
    public const int FullNameMaxLength = 120;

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

    /// <summary>The customer changes their own name and phone (CLI-02). Nothing changes when one of them is invalid.</summary>
    public void UpdateProfile(string fullName, string typedPhone, DateTimeOffset now)
    {
        var trimmedName = fullName.Trim();
        if (trimmedName.Length == 0)
        {
            throw new DomainRuleException("Informe o seu nome.");
        }

        if (trimmedName.Length > FullNameMaxLength)
        {
            throw new DomainRuleException($"Use no máximo {FullNameMaxLength} caracteres no nome.");
        }

        if (SingleLineText.HasInvalidCharacters(trimmedName))
        {
            throw new DomainRuleException("O nome tem caracteres inválidos.");
        }

        var phone = CustomerPhone.Normalize(typedPhone) ?? throw new DomainRuleException("Informe um telefone com DDD.");

        FullName = trimmedName;
        Phone = phone;
        UpdatedAt = now;
    }

    /// <summary>
    /// The phone of this customer is the phone of a customer registered by the owner: no orders until the owner links
    /// the two or says they are different people (RN-22, ADM-22).
    /// </summary>
    public void WaitForLinkReview() => IsAwaitingLinkReview = true;
}
