using Clothess.Core.Clothes;

namespace Clothess.UseCases.Clothes.GetClothes;

public sealed class GetClothesQuery : IRequest<IEnumerable<ProductDto>>
{
    public required ProductFilter Filter { get; init; }
}

public sealed class GetClothesQueryHandler
    : IRequestHandler<GetClothesQuery, IEnumerable<ProductDto>>
{
    private readonly IClothesRepository _repository;

    public GetClothesQueryHandler(IClothesRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProductDto>> HandleAsync(
        GetClothesQuery request,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _repository.GetAsync(request.Filter, cancellationToken);
        return result.Select(x => new ProductDto(x));
    }
}
