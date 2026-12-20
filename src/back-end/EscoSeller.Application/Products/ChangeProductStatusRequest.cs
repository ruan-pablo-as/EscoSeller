using EscoSeller.Domain.Products;

namespace EscoSeller.Application.Products;

/// <param name="ExpectedUpdatedAt">
/// The UpdatedAt of the product that was on the screen. If it is missing or is another one by now, nothing is saved (D-82).
/// </param>
public sealed record ChangeProductStatusRequest(ProductStatus? Status, DateTimeOffset? ExpectedUpdatedAt);
