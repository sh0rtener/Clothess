namespace Clothess.Core.Clothes;

public sealed record ProductFilter(
    string? Name,
    IEnumerable<ClothesColor>? Colors,
    IEnumerable<ClothesGender>? Genders,
    IEnumerable<ClothesSize>? Sizes,
    IEnumerable<ClothesType>? Types,
    Money? CostFrom,
    Money? CostTo,
    int Limit,
    int Offset,
    bool ShowEmpty = false
);

public interface IClothesRepository
{
    Task<IEnumerable<Product>> GetAsync(
        ProductFilter filter,
        CancellationToken cancellationToken = default
    );

    Task<int> CountAsync(ProductFilter filter, CancellationToken cancellationToken = default);

    Task<Product?> GetAsync(int id, CancellationToken cancellationToken = default);
    Task CreateAsync(Product product, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, Product product, CancellationToken cancellationToken = default);
}
