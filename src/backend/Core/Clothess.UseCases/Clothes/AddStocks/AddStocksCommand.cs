using Clothess.Core;
using Clothess.Core.Clothes;

namespace Clothess.UseCases.Clothes.AddStocks;

public sealed record AddStocksCommand(int ClothesId, int AddedStocks) : IRequest<Result>;

public sealed class AddStocksCommandHandler(IUnitOfWork unitOfWork, IClothesRepository repository)
    : IRequestHandler<AddStocksCommand, Result>
{
    private static readonly SemaphoreSlim _semaphore = new(1, 1);

    public async Task<Result> HandleAsync(
        AddStocksCommand request,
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
            var clothes = await repository.GetAsync(request.ClothesId, cancellationToken);

            if (clothes is null)
                return Result.Failure(new("Одежда не найдена", null, null));

            clothes.AddStocks(request.AddedStocks);
            await repository.UpdateAsync(clothes.Id, clothes, cancellationToken);
            await unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result.Success();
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
