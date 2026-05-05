using System;
using System.Collections.Generic;

namespace MoneyTransfer.Domain.Money;

/// <summary>
/// ISO-4217 currency. Immutable value object.
/// Encapsulates the alphabetic code and the number of decimal places
/// allowed for monetary amounts in this currency.
/// </summary>
public sealed class Currency : IEquatable<Currency>
{
    // A small built-in registry. In a real system this would be loaded
    // from an external source (e.g. an ISO-4217 data file or service).
    private static readonly IReadOnlyDictionary<string, byte> KnownCurrencies =
        new Dictionary<string, byte>(StringComparer.Ordinal)
        {
            ["EUR"] = 2,
            ["USD"] = 2,
            ["GBP"] = 2,
            ["CHF"] = 2,
            ["JPY"] = 0,
            ["BHD"] = 3,
            ["KWD"] = 3,
            ["CLF"] = 4,
        };

    public string AlphabeticCode { get; }
    public byte DecimalPlaces { get; }

    private Currency(string alphabeticCode, byte decimalPlaces)
    {
        AlphabeticCode = alphabeticCode;
        DecimalPlaces = decimalPlaces;
    }

    public static Currency Of(string alphabeticCode)
    {
        if (string.IsNullOrWhiteSpace(alphabeticCode))
            throw new ArgumentException("Currency code is required.", nameof(alphabeticCode));

        var code = alphabeticCode.ToUpperInvariant();

        if (!KnownCurrencies.TryGetValue(code, out var decimals))
            throw new ArgumentException($"Unknown ISO-4217 currency: {alphabeticCode}", nameof(alphabeticCode));

        return new Currency(code, decimals);
    }

    public bool Equals(Currency? other) =>
        other is not null && AlphabeticCode == other.AlphabeticCode;

    public override bool Equals(object? obj) => Equals(obj as Currency);
    public override int GetHashCode() => AlphabeticCode.GetHashCode();
    public override string ToString() => AlphabeticCode;

    public static bool operator ==(Currency? a, Currency? b) =>
        a is null ? b is null : a.Equals(b);

    public static bool operator !=(Currency? a, Currency? b) => !(a == b);
}
