namespace Clothess.Core.Orders;

public sealed record OrderFilter(
    IEnumerable<OrderStatus>? Statuses,
    Client? Client,
    Address? Address,
    DateTime? DateFrom,
    DateTime? DateTo,
    int Limit,
    int Offset
);

public interface IOrderRepository
{
    Task<IEnumerable<Order>> GetAsync(
        OrderFilter filter,
        CancellationToken cancellationToken = default
    );
    Task<Order?> GetAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Order order, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, Order order, CancellationToken cancellationToken = default);
}
