namespace EscoSeller.Domain.Finance;

public sealed class Credit
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public decimal Amount { get; private set; }
    public CreditReason Reason { get; private set; }

    /// <summary>The product given for free, when the reason is loyalty (RN-12).</summary>
    public Guid? ProductId { get; private set; }

    public string? Notes { get; private set; }
    public Guid CreatedBy { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public uint Version { get; private set; }

    private Credit()
    {
    }
}
