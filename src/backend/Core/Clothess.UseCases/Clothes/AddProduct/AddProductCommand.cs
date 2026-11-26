using Clothess.Core;
using Clothess.Core.Clothes;

namespace Clothess.UseCases.Clothes.AddProduct;

public sealed record AddProductCommand(ProductDto CreatedValue) : IRequest<Result>;

public sealed class AddProductCommandHandler : IRequestHandler<AddProductCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClothesRepository _clothesRepository;

    public AddProductCommandHandler(IUnitOfWork unitOfWork, IClothesRepository clothesRepository)
    {
        _unitOfWork = unitOfWork;
        _clothesRepository = clothesRepository;
    }

    public async Task<Result> HandleAsync(
        AddProductCommand request,
        CancellationToken cancellationToken = default
    )
    {
        await _unitOfWork.BeginTransactionAsync(
            System.Data.IsolationLevel.ReadCommitted,
            cancellationToken
        );

        try
        {
            var productResult = Product.Create(
                -1,
                request.CreatedValue.Name,
                request.CreatedValue.Description,
                request.CreatedValue.Color,
                request.CreatedValue.Gender,
                request.CreatedValue.Size,
                request.CreatedValue.Type,
                MoneyDto.ToDomain(request.CreatedValue.Cost).Value
                    ?? throw new ArgumentNullException(
                        "Не удалось преобразовать модель денег при создании одежды"
                    ),
                request.CreatedValue.Stock,
                request.CreatedValue.Images.ToList()
            );

            if (productResult.IsFailure && productResult.Error is not null)
                return Result.Failure(productResult.Error);

            await _clothesRepository.CreateAsync(productResult.Value!, cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result.Success();
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
