using System;

namespace MoneyTransfer.Domain.Money;

/// <summary>
/// Non-negative monetary amount paired with its currency.
/// Amount precision is normalized to the currency's ISO-4217 decimal places.
/// </summary>
public sealed class Money : IEquatable<Money>
{
    public decimal Amount { get; }
    public Currency Currency { get; }

    private Money(decimal amount, Currency currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money Of(decimal amount, Currency currency)
    {
        if (currency is null)
            throw new ArgumentNullException(nameof(currency));

        if (amount < 0m)
            throw new ArgumentOutOfRangeException(nameof(amount), "Money amount must be non-negative.");

        var normalized = decimal.Round(amount, currency.DecimalPlaces, MidpointRounding.ToEven);

        if (normalized != amount)
            throw new ArgumentException(
                $"Amount {amount} has more decimal places than allowed for {currency} ({currency.DecimalPlaces}).",
                nameof(amount));

        return new Money(normalized, currency);
    }

    public bool IsPositive => Amount > 0m;
    public bool IsZero => Amount == 0m;

    public bool SameCurrencyAs(Money other) =>
        other is not null && Currency == other.Currency;

    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);
        var result = Amount - other.Amount;
        if (result < 0m)
            throw new InvalidOperationException("Money subtraction would produce a negative amount.");
        return new Money(result, Currency);
    }

    private void EnsureSameCurrency(Money other)
    {
        if (other is null) throw new ArgumentNullException(nameof(other));
        if (!SameCurrencyAs(other))
            throw new InvalidOperationException(
                $"Currency mismatch: {Currency} vs {other.Currency}.");
    }

    public bool Equals(Money? other) =>
        other is not null && Amount == other.Amount && Currency == other.Currency;

    public override bool Equals(object? obj) => Equals(obj as Money);
    public override int GetHashCode() => HashCode.Combine(Amount, Currency);
    public override string ToString() => $"{Amount.ToString($"F{Currency.DecimalPlaces}")} {Currency}";
}
