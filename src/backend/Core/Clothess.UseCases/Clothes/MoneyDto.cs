using Clothess.Core;
using Clothess.Core.Clothes;

namespace Clothess.UseCases.Clothes;

public sealed class MoneyDto
{
    public decimal Cost { get; }
    public Currencies Currency { get; }

    public MoneyDto(Money money)
    {
        Cost = money.Cost;
        Currency = money.Currency;
    }

    public MoneyDto(decimal cost, Currencies currency)
    {
        Cost = cost;
        Currency = currency;
    }

    public static Result<Money> ToDomain(MoneyDto dto)
    {
        return Money.Create(dto.Cost, dto.Currency);
    }
}
