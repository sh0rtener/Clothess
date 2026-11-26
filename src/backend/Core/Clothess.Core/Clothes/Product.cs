namespace Clothess.Core.Clothes;

public sealed class Product : Entity
{
    private List<ClothesImage> _images = [];
    public int Id { get; init; }
    public string Name { get; init; } = null!;
    public string Description { get; init; } = null!;
    public ClothesColor Color { get; init; }
    public ClothesGender Gender { get; init; }
    public ClothesSize Size { get; init; }
    public ClothesType Type { get; init; }
    public Money Cost { get; init; } = null!;
    public IReadOnlyCollection<ClothesImage> Images => _images;
    public int Stock { get; private set; }

    private Product() { }

    public Result<int> AddStocks(int value)
    {
        if (value < 1)
            return Result<int>.Failure(new("Значение должно быть положительным", null, null));

        Stock += value;

        return Result<int>.Success(Stock);
    }

    public Result<int> Take()
    {
        if (Stock <= 0)
            return Result<int>.Failure(new("Товар закончился", null, null));

        Stock -= 1;

        return Result<int>.Success(Stock);
    }

    public static Result<Product> Create(
        int id,
        string name,
        string description,
        ClothesColor color,
        ClothesGender gender,
        ClothesSize size,
        ClothesType type,
        Money cost,
        int amount,
        List<ClothesImage> images
    )
    {
        try
        {
            GuardException.ThrowIfStringNullOrEmpty(name, nameof(name));
            GuardException.ThrowIfStringNullOrEmpty(description, nameof(description));
            GuardException.ThrowIfObjectIsNull(cost);
            GuardException.ValidateCost(cost);
            GuardException.ValidateEnums((int)color, typeof(ClothesColor), nameof(ClothesColor));
            GuardException.ValidateEnums((int)gender, typeof(ClothesGender), nameof(ClothesGender));
            GuardException.ValidateEnums((int)size, typeof(ClothesSize), nameof(ClothesSize));
            GuardException.ValidateEnums((int)type, typeof(ClothesType), nameof(ClothesType));

            return Result<Product>.Success(
                new Product()
                {
                    Id = id,
                    Name = name.Trim(),
                    Description = description.Trim(),
                    Color = color,
                    Gender = gender,
                    Size = size,
                    Type = type,
                    Cost = cost,
                    Stock = amount,
                    _images = images,
                }
            );
        }
        catch (CoreException ex)
        {
            return Result<Product>.Failure(new(ex.Message, "", ex));
        }
    }
}
