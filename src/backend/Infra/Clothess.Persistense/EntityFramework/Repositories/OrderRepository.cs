using Clothess.Core.Orders;
using Microsoft.EntityFrameworkCore;

namespace Clothess.Persistense.EntityFramework.Repositories;

public sealed class OrderRepository(AppDbContext context) : IOrderRepository
{
    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        await context.Orders.AddAsync(order, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<IEnumerable<Order>> GetAsync(
        OrderFilter filter,
        CancellationToken cancellationToken = default
    )
    {
        throw new NotImplementedException();
    }

    public async Task<Order?> GetAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Orders.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task UpdateAsync(
        int id,
        Order order,
        CancellationToken cancellationToken = default
    )
    {
        var existing = await context.Orders.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (existing is null)
            throw new KeyNotFoundException(nameof(Order));

        context.Entry(existing).CurrentValues.SetValues(order);

        await context.SaveChangesAsync(cancellationToken);
    }
}
