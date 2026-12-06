using EscoSeller.Domain.Customers;
using EscoSeller.Infra.Data.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EscoSeller.Infra.Data.Configurations;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.Property(customer => customer.Id).GeneratedByDatabase();
        builder.Property(customer => customer.Balance).IsMoney().HasDefaultValue(0m);
        builder.Property(customer => customer.IsAwaitingLinkReview).HasColumnName("awaiting_link_review").HasDefaultValue(false);
        builder.Property(customer => customer.CreatedAt).DefaultsToNow();
        builder.Property(customer => customer.UpdatedAt).DefaultsToNow();

        builder.HasIndex(customer => customer.AuthUserId).IsUnique();
        builder.HasIndex(customer => customer.Phone);
    }
}
