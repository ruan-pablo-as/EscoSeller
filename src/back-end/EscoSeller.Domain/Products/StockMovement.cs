namespace EscoSeller.Domain.Products;

/// <summary>One entry of the stock "statement": the sum of all changes is the product stock (RN-23).</summary>
public sealed class StockMovement
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }

    /// <summary>Signed: +24 when the week's production arrives, -2 when an order is confirmed.</summary>
    public int QuantityChange { get; private set; }

    public StockMovementReason Reason { get; private set; }
    public Guid? OrderId { get; private set; }
    public string? Notes { get; private set; }
    public Guid CreatedBy { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private StockMovement()
    {
    }
}
