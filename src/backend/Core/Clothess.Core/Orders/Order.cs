using Clothess.Core.Clothes;

namespace Clothess.Core.Orders;

public sealed class Order : Entity
{
    private List<Product> _items = [];
    public int Id { get; init; }
    public OrderStatus Status { get; private set; } = OrderStatus.Created;
    public Client Client { get; init; } = null!;
    public Address Address { get; init; } = null!;
    public IReadOnlyCollection<Product> Clothes => _items;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    private Order() { }

    public static Result<Order> Create(
        int id,
        OrderStatus status,
        Client client,
        Address address,
        DateTime createdAt,
        DateTime updatedAt,
        List<Product> products
    )
    {
        try
        {
            GuardException.ThrowIfObjectIsNull(client, nameof(client));
            GuardException.ThrowIfObjectIsNull(address, nameof(address));

            foreach (var product in products)
            {
                if (product.Stock <= 0)
                    return Result<Order>.Failure(
                        new(
                            $"Невозможно оформить заказ. Остатки товара {product.Name} закончились",
                            null,
                            null
                        )
                    );
            }

            return Result<Order>.Success(
                new Order()
                {
                    Id = id,
                    Status = status,
                    Client = client,
                    Address = address,
                    CreatedAt = createdAt,
                    UpdatedAt = updatedAt,
                    _items = products,
                }
            );
        }
        catch (CoreException ex)
        {
            return Result<Order>.Failure(new(ex.Message, null, ex));
        }
    }

    public static Result<Order> Create(
        int id,
        Client client,
        Address address,
        List<Product> products
    )
    {
        return Create(
            id,
            OrderStatus.Created,
            client,
            address,
            DateTime.UtcNow,
            DateTime.UtcNow,
            products
        );
    }

    public Result<int> ChangeStatus(OrderStatus status)
    {
        try
        {
            TryChangeStatus(status);
            Status = status;
            UpdatedAt = DateTime.Now;
            return Result<int>.Success((int)status);
        }
        catch (CoreException ex)
        {
            return Result<int>.Failure(new(ex.Message, null, ex));
        }
    }

    private void TryChangeStatus(OrderStatus status)
    {
        if (Status == OrderStatus.Cancelled || Status == OrderStatus.Completed)
            throw new CoreException(
                "Нельзя проводить операции с отмененным или завершенным товаром"
            );

        if (Status >= status)
            throw new CoreException(
                "Обнаружено изменения жизненного цикла заказа в обратную сторону, что запрещено!"
            );
    }
}
