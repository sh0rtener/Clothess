using Clothess.Core;
using Clothess.Core.Clothes;

namespace Clothess.UseCases.Clothes;

public sealed class ProductDto
{
    public int Id { get; }
    public string Name { get; } = null!;
    public string Description { get; } = null!;
    public ClothesColor Color { get; }
    public ClothesGender Gender { get; }
    public ClothesSize Size { get; }
    public ClothesType Type { get; }
    public MoneyDto Cost { get; } = null!;
    public int Stock { get; }
    public IReadOnlyCollection<ClothesImage> Images;

    public ProductDto(Product product)
    {
        Id = product.Id;
        Name = product.Name;
        Description = product.Description;
        Color = product.Color;
        Gender = product.Gender;
        Size = product.Size;
        Cost = new MoneyDto(product.Cost.Cost, product.Cost.Currency);
        Stock = product.Stock;
        Images = product.Images;
    }

    public ProductDto(
        int id,
        string name,
        string description,
        ClothesColor color,
        ClothesGender gender,
        ClothesSize size,
        ClothesType type,
        Money money,
        int stock,
        List<ClothesImage> images
    )
    {
        Id = id;
        Name = name;
        Description = description;
        Color = color;
        Gender = gender;
        Size = size;
        Type = type;
        Cost = new MoneyDto(money.Cost, money.Currency);
        Stock = stock;
        Images = images;
    }

    public static Result<Product> ToDomain(ProductDto dto)
    {
        return Product.Create(
            dto.Id,
            dto.Name,
            dto.Description,
            dto.Color,
            dto.Gender,
            dto.Size,
            dto.Type,
            Money.Create(dto.Cost.Cost, dto.Cost.Currency).Value
                ?? throw new ArgumentNullException("Произошла ошибка при создании модели продукта"),
            dto.Stock,
            dto.Images.ToList()
        );
    }
}
