using EscoSeller.Domain.Orders;
using EscoSeller.Domain.Products;
using EscoSeller.Infra.Data.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EscoSeller.Infra.Data.Configurations;

internal sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("ck_order_items_unit_price_not_negative", "unit_price >= 0");
            table.HasCheckConstraint("ck_order_items_quantity_positive", "quantity > 0");
        });

        builder.Property(item => item.Id).GeneratedByDatabase();
        builder.Property(item => item.UnitPrice).IsMoney();

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(item => item.DeliveryDate);
    }
}
