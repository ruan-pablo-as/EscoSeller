using EscoSeller.Domain.Products;
using EscoSeller.Infra.Data.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EscoSeller.Infra.Data.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    // At least three digits that keep growing: EC001, EC042, EC1000 (RN-20).
    private const string NextProductCode = $"'EC' || to_char(nextval('{EscoSellerDbContext.ProductCodeSequence}'), 'FM999999000')";

    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("ck_products_unit_price_not_negative", "unit_price >= 0");
            table.HasCheckConstraint("ck_products_stock_quantity_not_negative", "stock_quantity >= 0");
            table.HasAllowedValues<ProductStatus>("ck_products_status", "status");
        });

        builder.Property(product => product.Id).GeneratedByDatabase();

        // An empty code means "not generated yet": EF Core leaves it out of the insert so the database creates it.
        builder.Property(product => product.Code).HasDefaultValueSql(NextProductCode).HasSentinel(string.Empty);

        builder.Property(product => product.UnitPrice).IsMoney();
        builder.Property(product => product.StockQuantity).HasDefaultValue(0);
        builder.Property(product => product.IsMadeToOrder).HasColumnName("made_to_order").HasDefaultValue(false);
        builder.Property(product => product.Status).StoredAsSnakeCaseText();
        builder.Property(product => product.CreatedAt).DefaultsToNow();
        builder.Property(product => product.UpdatedAt).DefaultsToNow();
        builder.Property(product => product.Version).IsRowVersion();

        builder.HasIndex(product => product.Code).IsUnique();

        builder.HasMany(product => product.Images)
            .WithOne()
            .HasForeignKey(image => image.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
