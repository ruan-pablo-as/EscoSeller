using EscoSeller.Domain.Orders;
using EscoSeller.Domain.Products;
using EscoSeller.Infra.Data.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EscoSeller.Infra.Data.Configurations;

internal sealed class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("ck_stock_movements_quantity_change_not_zero", "quantity_change <> 0");
            table.HasAllowedValues<StockMovementReason>("ck_stock_movements_reason", "reason");
        });

        builder.Property(movement => movement.Id).GeneratedByDatabase();
        builder.Property(movement => movement.Reason).StoredAsSnakeCaseText();
        builder.Property(movement => movement.CreatedAt).DefaultsToNow();

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(movement => movement.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Order>()
            .WithMany()
            .HasForeignKey(movement => movement.OrderId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(movement => new { movement.ProductId, movement.CreatedAt });
    }
}
