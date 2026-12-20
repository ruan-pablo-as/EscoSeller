namespace EscoSeller.Domain.Products;

/// <summary>RN-01. "Esgotado" is not a status: see <see cref="Product.IsSoldOut"/> (RN-02).</summary>
public enum ProductStatus
{
    Draft,
    Active,
    Inactive,
    Discontinued,
}
