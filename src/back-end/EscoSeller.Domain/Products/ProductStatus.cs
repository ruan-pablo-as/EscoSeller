namespace EscoSeller.Domain.Products;

/// <summary>RN-01. "Esgotado" is not a status: it is an active product with zero stock (RN-02).</summary>
public enum ProductStatus
{
    Active,
    Inactive,
    Discontinued,
}
