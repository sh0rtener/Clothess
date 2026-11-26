using Clothess.Core.Clothes;

namespace Clothess.UseCases.Clothes.GetProduct;

public sealed class GetProductQuery : IRequest<ProductDto?>
{
    public required int Id { get; init; }
}

public sealed class GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductDto?>
{
    private readonly IClothesRepository _repository;

    public GetProductQueryHandler(IClothesRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProductDto?> HandleAsync(
        GetProductQuery request,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _repository.GetAsync(request.Id, cancellationToken);
        return result is null ? null : new ProductDto(result);
    }
}
