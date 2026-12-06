using EscoSeller.Domain.Customers;
using EscoSeller.Domain.Finance;
using EscoSeller.Infra.Data.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EscoSeller.Infra.Data.Configurations;

internal sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("ck_payments_amount_positive", "amount > 0");
            table.HasAllowedValues<PaymentMethod>("ck_payments_method", "method");
        });

        builder.Property(payment => payment.Id).GeneratedByDatabase();
        builder.Property(payment => payment.Amount).IsMoney();
        builder.Property(payment => payment.Method).StoredAsSnakeCaseText();
        builder.Property(payment => payment.CreatedAt).DefaultsToNow();
        builder.Property(payment => payment.UpdatedAt).DefaultsToNow();
        builder.Property(payment => payment.Version).IsRowVersion();

        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(payment => payment.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(payment => new { payment.CustomerId, payment.PaidAt });
    }
}
