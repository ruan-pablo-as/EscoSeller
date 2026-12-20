namespace EscoSeller.Domain.Products;

/// <summary>What the owner types about a product (ADM-01). Status and stock have their own operations.</summary>
public sealed record ProductData(string Name, string? Description, decimal UnitPrice, bool IsMadeToOrder);
