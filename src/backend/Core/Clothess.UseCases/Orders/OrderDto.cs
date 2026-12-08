using Clothess.Core;
using Clothess.Core.Orders;
using Clothess.UseCases.Clothes;

namespace Clothess.UseCases.Orders;

public sealed class OrderDto
{
    public int Id { get; set; }
    public OrderStatus Status { get; set; }
    public ClientDto Client { get; set; } = null!;
    public AddressDto Address { get; set; } = null!;
    public List<ProductDto> Clothes { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public OrderDto() { }

    public OrderDto(Order order)
    {
        Id = order.Id;
        Status = order.Status;
        Client = new ClientDto(order.Client);
        Address = new AddressDto(order.Address);
        Clothes = order.Clothes.Select(x => new ProductDto(x)).ToList();
        CreatedAt = order.CreatedAt;
        UpdatedAt = order.UpdatedAt;
    }

    public static Result<Order> ToDomain(OrderDto dto)
    {
        return Order.Create(
            dto.Id,
            dto.Status,
            Core.Orders.Client.Create(
                dto.Client.Firstname,
                dto.Client.Lastname,
                dto.Client.Phone,
                dto.Client.Email
            ).Value
                ?? throw new InvalidDataException("Не удалось преобразовать в доменную модель"),
            Core.Orders.Address.Create(
                dto.Address.Country,
                dto.Address.RegionCode,
                dto.Address.City,
                dto.Address.Street,
                dto.Address.Building,
                dto.Address.Apartment,
                dto.Address.PostalCode,
                dto.Address.Latitude,
                dto.Address.Longitude
            ).Value
                ?? throw new InvalidDataException("Не удалось преобразовать в доменную модель"),
            dto.CreatedAt,
            dto.UpdatedAt,
            dto.Clothes.Select(x =>
                    ProductDto.ToDomain(x).Value
                    ?? throw new InvalidDataException("Не удалось преобразовать в доменную модель")
                )
                .ToList()
        );
    }
}
