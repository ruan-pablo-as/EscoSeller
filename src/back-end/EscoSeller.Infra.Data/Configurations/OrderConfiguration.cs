using EscoSeller.Domain.Customers;
using EscoSeller.Domain.Orders;
using EscoSeller.Infra.Data.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EscoSeller.Infra.Data.Configurations;

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("ck_orders_total_amount_not_negative", "total_amount >= 0");
            table.HasAllowedValues<OrderOrigin>("ck_orders_origin", "origin");
            table.HasAllowedValues<OrderStatus>("ck_orders_status", "status");
        });

        builder.Property(order => order.Id).GeneratedByDatabase();
        builder.Property(order => order.Origin).StoredAsSnakeCaseText();
        builder.Property(order => order.Status).StoredAsSnakeCaseText();
        builder.Property(order => order.TotalAmount).IsMoney();
        builder.Property(order => order.CreatedAt).DefaultsToNow();
        builder.Property(order => order.UpdatedAt).DefaultsToNow();
        builder.Property(order => order.Version).IsRowVersion();

        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(order => order.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(order => order.Items)
            .WithOne()
            .HasForeignKey(item => item.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(order => new { order.CustomerId, order.Status });
        builder.HasIndex(order => order.ConfirmedAt);
    }
}
