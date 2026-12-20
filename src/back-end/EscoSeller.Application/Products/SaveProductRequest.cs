using EscoSeller.Domain.Products;

namespace EscoSeller.Application.Products;

/// <summary>What the owner types when creating or editing a product (ADM-01).</summary>
/// <param name="ExpectedUpdatedAt">
/// Required when editing: the UpdatedAt of the product that was on the screen. If it is missing or is another one by now,
/// nothing is saved (D-82).
/// </param>
public sealed record SaveProductRequest(
    string? Name,
    string? Description,
    decimal? UnitPrice,
    bool? IsMadeToOrder,
    DateTimeOffset? ExpectedUpdatedAt = null)
{
    public ProductData ToProductData() => new(Name ?? string.Empty, Description, UnitPrice ?? 0, IsMadeToOrder ?? false);
}
