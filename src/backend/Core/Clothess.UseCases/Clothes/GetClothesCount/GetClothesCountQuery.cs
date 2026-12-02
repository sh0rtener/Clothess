using Clothess.Core.Clothes;

namespace Clothess.UseCases.Clothes.GetClothesCount;

public sealed class GetClothesCountQuery : IRequest<int>
{
    public required ProductFilter Filter { get; init; }
}

public sealed class GetClothesCountQueryHandler(IClothesRepository clothesRepository)
    : IRequestHandler<GetClothesCountQuery, int>
{
    public async Task<int> HandleAsync(
        GetClothesCountQuery request,
        CancellationToken cancellationToken = default
    )
    {
        return await clothesRepository.CountAsync(request.Filter, cancellationToken);
    }
}
