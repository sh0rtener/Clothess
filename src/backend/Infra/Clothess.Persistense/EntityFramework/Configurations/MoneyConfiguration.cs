using Clothess.Core.Clothes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clothess.Persistense.EntityFramework.Configurations;

public static class MoneyConfiguration
{
    public static void Configure(
        OwnedNavigationBuilder<Product, Money> builder)
    {
        builder.Property(x => x.Cost)
            .HasColumnName("cost")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.Currency)
            .HasColumnName("currency")
            .HasConversion<int>()
            .IsRequired();
    }
}