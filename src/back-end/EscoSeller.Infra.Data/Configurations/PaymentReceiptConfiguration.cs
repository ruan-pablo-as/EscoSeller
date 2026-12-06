using EscoSeller.Domain.Customers;
using EscoSeller.Domain.Finance;
using EscoSeller.Infra.Data.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EscoSeller.Infra.Data.Configurations;

internal sealed class PaymentReceiptConfiguration : IEntityTypeConfiguration<PaymentReceipt>
{
    public void Configure(EntityTypeBuilder<PaymentReceipt> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("ck_payment_receipts_informed_amount_positive", "informed_amount > 0");
            table.HasAllowedValues<PaymentReceiptStatus>("ck_payment_receipts_status", "status");
            table.HasCheckConstraint(
                "ck_payment_receipts_payment_only_when_accepted",
                "(status = 'accepted') = (payment_id is not null)");
        });

        builder.Property(receipt => receipt.Id).GeneratedByDatabase();
        builder.Property(receipt => receipt.InformedAmount).IsMoney();
        builder.Property(receipt => receipt.Status).StoredAsSnakeCaseText();
        builder.Property(receipt => receipt.CreatedAt).DefaultsToNow();

        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(receipt => receipt.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // A receipt can only point to a payment of the same customer, and a payment comes from at most one receipt.
        // Deleting that payment is blocked until the receipt goes back to "pending" (RN-13).
        builder.HasOne<Payment>()
            .WithOne()
            .HasForeignKey<PaymentReceipt>(receipt => new { receipt.PaymentId, receipt.CustomerId })
            .HasPrincipalKey<Payment>(payment => new { payment.Id, payment.CustomerId })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(receipt => receipt.Status);
    }
}
