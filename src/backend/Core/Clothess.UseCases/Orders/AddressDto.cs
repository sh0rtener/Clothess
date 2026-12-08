using Clothess.Core;
using Clothess.Core.Orders;

namespace Clothess.UseCases.Orders;

public sealed class AddressDto
{
    public string Country { get; set; } = null!;
    public int RegionCode { get; set; }
    public string City { get; set; } = null!;
    public string Street { get; set; } = null!;
    public string Building { get; set; } = null!;
    public string Apartment { get; set; } = null!;
    public string PostalCode { get; set; } = null!;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    public AddressDto() { }

    public AddressDto(Address address)
    {
        Country = address.Country;
        RegionCode = address.RegionCode;
        City = address.City;
        Street = address.Street;
        Building = address.Building;
        Apartment = address.Apartament;
        PostalCode = address.PostalCode;
        Latitude = address.Latitude;
        Longitude = address.Longitude;
    }

    public static Result<Address> ToDomain(AddressDto dto)
    {
        return Address.Create(
            dto.Country,
            dto.RegionCode,
            dto.City,
            dto.Street,
            dto.Building,
            dto.Apartment,
            dto.PostalCode,
            dto.Latitude,
            dto.Longitude
        );
    }
}
