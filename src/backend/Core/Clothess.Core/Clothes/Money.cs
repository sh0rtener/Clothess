namespace Clothess.Core.Clothes;

public enum Currencies
{
    Usd = 1,
    Rub = 2,
}

public sealed class Money : IEquatable<Money>
{
    public decimal Cost { get; init; }
    public Currencies Currency { get; init; }

    public static Result<Money> Create(decimal cost, Currencies currency)
    {
        return Result<Money>.Success(new Money() { Cost = cost, Currency = currency });
    }

    public bool Equals(Money? other)
    {
        if (other is null)
            return false;
        return other.Cost == Cost && other.Currency == Currency;
    }
}
