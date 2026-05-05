using System;

namespace MoneyTransfer.Domain.Transfers;

/// <summary>
/// UTC instant after which a transfer is considered expired.
/// </summary>
public sealed class ExpirationTimestamp : IEquatable<ExpirationTimestamp>
{
    public DateTime UtcValue { get; }

    private ExpirationTimestamp(DateTime utcValue)
    {
        UtcValue = utcValue;
    }

    public static ExpirationTimestamp At(DateTime utcValue)
    {
        if (utcValue.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Expiration must be a UTC timestamp.", nameof(utcValue));
        return new ExpirationTimestamp(utcValue);
    }

    public bool HasPassed(DateTime utcNow)
    {
        if (utcNow.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Comparison time must be UTC.", nameof(utcNow));
        return utcNow >= UtcValue;
    }

    public bool Equals(ExpirationTimestamp? other) =>
        other is not null && UtcValue == other.UtcValue;

    public override bool Equals(object? obj) => Equals(obj as ExpirationTimestamp);
    public override int GetHashCode() => UtcValue.GetHashCode();
    public override string ToString() => UtcValue.ToString("O");
}
