using System;

namespace MoneyTransfer.Domain.Common;

/// <summary>
/// Base class for strongly-typed GUID identifiers.
/// Prevents accidental swapping of e.g. AccountId and TransferId in method signatures.
/// </summary>
public abstract class TypedId<TSelf> : IEquatable<TypedId<TSelf>>
    where TSelf : TypedId<TSelf>
{
    public Guid Value { get; }

    protected TypedId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException($"{typeof(TSelf).Name} cannot be empty.", nameof(value));
        Value = value;
    }

    public bool Equals(TypedId<TSelf>? other) =>
        other is not null && GetType() == other.GetType() && Value == other.Value;

    public override bool Equals(object? obj) => Equals(obj as TypedId<TSelf>);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => $"{GetType().Name}({Value})";
}
