using Clothess.Core;
using Clothess.Core.Clothes;

namespace Clothess.UseCases.Clothes;

public sealed class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public ClothesColor Color { get; set; }
    public ClothesGender Gender { get; set; }
    public ClothesSize Size { get; set; }
    public ClothesType Type { get; set; }
    public MoneyDto Cost { get; set; } = null!;
    public int Stock { get; set; }
    public List<ClothesImage> Images { get; set; } = [];
#pragma warning disable CS8618 // Поле, не допускающее значения NULL, должно содержать значение, отличное от NULL, при выходе из конструктора. Рассмотрите возможность добавления модификатора "required" или объявления значения, допускающего значение NULL.
    public ProductDto() { }
#pragma warning restore CS8618 // Поле, не допускающее значения NULL, должно содержать значение, отличное от NULL, при выходе из конструктора. Рассмотрите возможность добавления модификатора "required" или объявления значения, допускающего значение NULL.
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
        Images = product.Images.ToList();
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
