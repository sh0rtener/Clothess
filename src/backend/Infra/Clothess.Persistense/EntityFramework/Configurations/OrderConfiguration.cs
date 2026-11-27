using Clothess.Core.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clothess.Persistense.EntityFramework.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Status).HasConversion<int>().IsRequired();
        builder.HasMany(x => x.Clothes).WithMany().UsingEntity("order_products");
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.Property(x => x.UpdatedAt).IsRequired();

        builder.ComplexProperty(
            x => x.Client,
            client =>
            {
                client
                    .Property(x => x.Firstname)
                    .HasColumnName("client_firstname")
                    .HasMaxLength(128)
                    .IsRequired();

                client
                    .Property(x => x.Lastname)
                    .HasColumnName("client_lastname")
                    .HasMaxLength(128)
                    .IsRequired();

                client
                    .Property(x => x.Phone)
                    .HasColumnName("client_phone")
                    .HasMaxLength(32)
                    .IsRequired();

                client
                    .Property(x => x.Email)
                    .HasColumnName("client_email")
                    .HasMaxLength(256)
                    .IsRequired();
            }
        );

        builder.ComplexProperty(
            x => x.Address,
            address =>
            {
                address
                    .Property(x => x.Country)
                    .HasColumnName("address_country")
                    .HasMaxLength(128)
                    .IsRequired();

                address
                    .Property(x => x.RegionCode)
                    .HasColumnName("address_region_code")
                    .IsRequired();

                address
                    .Property(x => x.City)
                    .HasColumnName("address_city")
                    .HasMaxLength(128)
                    .IsRequired();

                address
                    .Property(x => x.Street)
                    .HasColumnName("address_street")
                    .HasMaxLength(256)
                    .IsRequired();

                address
                    .Property(x => x.Building)
                    .HasColumnName("address_building")
                    .HasMaxLength(32)
                    .IsRequired();

                address
                    .Property(x => x.Apartament)
                    .HasColumnName("address_apartment")
                    .HasMaxLength(32)
                    .IsRequired();

                address
                    .Property(x => x.PostalCode)
                    .HasColumnName("address_postal_code")
                    .HasMaxLength(16)
                    .IsRequired();

                address
                    .Property(x => x.Latitude)
                    .HasColumnName("address_latitude")
                    .HasPrecision(10, 7)
                    .IsRequired();

                address
                    .Property(x => x.Longitude)
                    .HasColumnName("address_longitude")
                    .HasPrecision(10, 7)
                    .IsRequired();
            }
        );
    }
}
