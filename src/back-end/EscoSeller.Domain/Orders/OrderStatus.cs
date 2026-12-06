namespace EscoSeller.Domain.Orders;

/// <summary>RN-05. Whether an order is paid is calculated, not stored.</summary>
public enum OrderStatus
{
    AwaitingCustomerApproval,
    Confirmed,
    Rejected,
    Cancelled,
}
