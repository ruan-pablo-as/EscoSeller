namespace EscoSeller.Application.Products;

/// <param name="CountedQuantity">How many units are free to sell now. The API saves the difference to the current stock (RN-23).</param>
/// <param name="ExpectedStockQuantity">
/// The stock the page showed when the owner started counting. If a sale or a production changed it since, the count is
/// refused instead of silently undoing that movement (D-83).
/// </param>
public sealed record AdjustStockRequest(int? CountedQuantity, int? ExpectedStockQuantity, string? Notes);
