namespace EscoSeller.Domain.Finance;

/// <summary>A Pix receipt sent by the customer. Accepting it creates a payment (RN-13).</summary>
public sealed class PaymentReceipt
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }

    /// <summary>Empty after the file is deleted, 90 days after the review.</summary>
    public string? StoragePath { get; private set; }

    public decimal InformedAmount { get; private set; }
    public string? Notes { get; private set; }
    public PaymentReceiptStatus Status { get; private set; }
    public Guid? PaymentId { get; private set; }
    public DateTimeOffset? ReviewedAt { get; private set; }
    public DateTimeOffset? FileDeletedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private PaymentReceipt()
    {
    }
}
