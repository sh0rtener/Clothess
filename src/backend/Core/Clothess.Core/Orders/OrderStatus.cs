namespace Clothess.Core.Orders;

public enum OrderStatus
{
    Created = 1,
    Assembled,
    InDelivery,
    Completed,
    Cancelled = 999,
}
