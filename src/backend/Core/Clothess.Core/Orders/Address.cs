namespace Clothess.Core.Orders;

public sealed class Address
{
    public string Country { get; init; } = "Россия";
    public int RegionCode { get; init; }
    public string City { get; init; } = null!;
    public string Street { get; init; } = null!;
    public string Building { get; init; } = null!;
    public string Apartament { get; init; } = null!;
    public string PostalCode { get; init; } = null!;
    public decimal Latitude { get; init; }
    public decimal Longitude { get; init; }

    public static Result<Address> Create(
        string country,
        int regionCode,
        string city,
        string street,
        string building,
        string apartament,
        string postalCode,
        decimal latitude,
        decimal longitude
    )
    {
        try
        {
            GuardException.ThrowIfStringNullOrEmpty(city);
            GuardException.ThrowIfStringNullOrEmpty(street);
            GuardException.ThrowIfStringNullOrEmpty(building);
            GuardException.ThrowIfStringNullOrEmpty(apartament);
            GuardException.ThrowIfStringNullOrEmpty(postalCode);

            return Result<Address>.Success(
                new Address()
                {
                    Country = country,
                    RegionCode = regionCode,
                    City = city,
                    Street = street,
                    Building = building,
                    Apartament = apartament,
                    PostalCode = postalCode,
                    Latitude = latitude,
                    Longitude = longitude,
                }
            );
        }
        catch (CoreException ex)
        {
            return Result<Address>.Failure(new(ex.Message, null, ex));
        }
    }
}
