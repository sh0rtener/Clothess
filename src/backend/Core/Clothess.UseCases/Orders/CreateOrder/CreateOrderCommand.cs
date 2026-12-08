using Clothess.Core;
using Clothess.Core.Clothes;
using Clothess.Core.Orders;

namespace Clothess.UseCases.Orders.CreateOrder;

public sealed record ProductOrderValue(int Id);

public sealed class CreateOrderCommand : IRequest<Result<OrderDto>>
{
    public required List<ProductOrderValue> Products { get; init; } = [];
    public required ClientDto Client { get; init; }
    public required AddressDto Address { get; init; }
}

public sealed class CreateOrderCommandHandler(
    IUnitOfWork unitOfWork,
    IOrderRepository orderRepository,
    IClothesRepository clothesRepository
) : IRequestHandler<CreateOrderCommand, Result<OrderDto>>
{
    private static readonly SemaphoreSlim _semaphore = new(1, 1);

    public async Task<Result<OrderDto>> HandleAsync(
        CreateOrderCommand request,
        CancellationToken cancellationToken = default
    )
    {
        await _semaphore.WaitAsync(cancellationToken);

        try
        {
            await unitOfWork.BeginTransactionAsync(
                System.Data.IsolationLevel.ReadCommitted,
                cancellationToken
            );

            var products = new List<Product>();

            foreach (var productId in request.Products)
            {
                var result = await clothesRepository.GetAsync(productId.Id, cancellationToken);

                if (result is null)
                {
                    await unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return Result<OrderDto>.Failure(
                        new($"Не найден товар с идентификатором {productId.Id}", null, null)
                    );
                }
                products.Add(result);
            }

            var client = ClientDto.ToDomain(request.Client);

            if (client.IsFailure)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result<OrderDto>.Failure(client.Error!);
            }

            var address = AddressDto.ToDomain(request.Address);

            if (address.IsFailure)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result<OrderDto>.Failure(address.Error!);
            }

            var orderResult = Order.Create(0, client.Value!, address.Value!, products);

            if (orderResult.IsFailure)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result<OrderDto>.Failure(orderResult.Error!);
            }

            var order =
                orderResult.Value
                ?? throw new InvalidDataException("Ошибка при создании доменной модели");

            foreach (var product in order.Clothes)
            {
                var tryTake = product.Take();

                if (tryTake.IsFailure)
                {
                    await unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return Result<OrderDto>.Failure(tryTake.Error!);
                }
            }

            await orderRepository.AddAsync(order, cancellationToken);

            await unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result<OrderDto>.Success(new OrderDto(order));
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
        finally
        {
            _semaphore.Release();
        }
    }
}
