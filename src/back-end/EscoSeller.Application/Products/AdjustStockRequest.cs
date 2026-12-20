namespace EscoSeller.Application.Products;

/// <param name="QuantityChange">Signed: +3 when three units were found, -2 when two were discarded.</param>
public sealed record AdjustStockRequest(int QuantityChange, string? Notes);
