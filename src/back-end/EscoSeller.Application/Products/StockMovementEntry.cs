using EscoSeller.Domain.Products;

namespace EscoSeller.Application.Products;

/// <summary>A line of the stock history of a product (ADM-04).</summary>
public sealed record StockMovementEntry(Guid Id, int QuantityChange, StockMovementReason Reason, string? Notes, DateTimeOffset CreatedAt)
{
    public static StockMovementEntry From(StockMovement movement) =>
        new(movement.Id, movement.QuantityChange, movement.Reason, movement.Notes, movement.CreatedAt);
}
