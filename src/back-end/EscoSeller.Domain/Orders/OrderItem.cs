namespace EscoSeller.Domain.Orders;

public sealed class OrderItem
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }

    /// <summary>Name and price as they were when the order was placed (RN-04).</summary>
    public string ProductName { get; private set; } = string.Empty;

    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public DateOnly DeliveryDate { get; private set; }

    /// <summary>Restricted weekday or made-to-order product: the owner must contact the customer (RN-18).</summary>
    public bool RequiresOwnerContact { get; private set; }

    private OrderItem()
    {
    }
}
