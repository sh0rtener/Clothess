using Clothess.Core.Clothes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clothess.Persistense.EntityFramework.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Name).HasMaxLength(256).IsRequired();

        builder.Property(x => x.Description).IsRequired();

        builder.Property(x => x.Color).HasConversion<int>();

        builder.Property(x => x.Gender).HasConversion<int>();

        builder.Property(x => x.Size).HasConversion<int>();

        builder.Property(x => x.Type).HasConversion<int>();

        builder.Property(x => x.Stock);

        builder.OwnsOne(x => x.Cost, MoneyConfiguration.Configure);

        builder.Navigation(x => x.Cost).IsRequired();

        builder.OwnsMany(
            x => x.Images,
            images =>
            {
                images.ToTable("product_images");

                images.WithOwner().HasForeignKey("ProductId");

                images.HasKey(x => x.Id);

                images.Property(x => x.Id).ValueGeneratedNever();

                images.Property(x => x.Url).HasMaxLength(2048).IsRequired();

                images.Property(x => x.SortOrdering).IsRequired();

                images.HasIndex("ProductId", nameof(ClothesImage.SortOrdering));
            }
        );

        builder
            .Navigation(x => x.Images)
            .HasField("_images")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
