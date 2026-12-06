using EscoSeller.Domain.Customers;
using EscoSeller.Domain.Finance;
using EscoSeller.Domain.Products;
using EscoSeller.Infra.Data.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EscoSeller.Infra.Data.Configurations;

internal sealed class CreditConfiguration : IEntityTypeConfiguration<Credit>
{
    public void Configure(EntityTypeBuilder<Credit> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("ck_credits_amount_positive", "amount > 0");
            table.HasAllowedValues<CreditReason>("ck_credits_reason", "reason");
        });

        builder.Property(credit => credit.Id).GeneratedByDatabase();
        builder.Property(credit => credit.Amount).IsMoney();
        builder.Property(credit => credit.Reason).StoredAsSnakeCaseText();
        builder.Property(credit => credit.CreatedAt).DefaultsToNow();
        builder.Property(credit => credit.UpdatedAt).DefaultsToNow();
        builder.Property(credit => credit.Version).IsRowVersion();

        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(credit => credit.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // The product given for loyalty stays in the history (RN-12): such a product is discontinued, never deleted.
        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(credit => credit.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(credit => new { credit.CustomerId, credit.CreatedAt });
    }
}
