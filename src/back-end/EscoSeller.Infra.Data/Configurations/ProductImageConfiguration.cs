using EscoSeller.Domain.Products;
using EscoSeller.Infra.Data.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EscoSeller.Infra.Data.Configurations;

internal sealed class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.Property(image => image.Id).GeneratedByDatabase();
        builder.Property(image => image.CreatedAt).DefaultsToNow();

        builder.HasIndex(image => new { image.ProductId, image.SortOrder }).IsUnique();
    }
}
