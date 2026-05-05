using System;
using MoneyTransfer.Domain.Accounts;

namespace MoneyTransfer.Domain.Transfers;

/// <summary>
/// Immutable pair (source, destination). Guarantees the two accounts differ.
/// </summary>
public sealed class TransferEndpoints
{
    public AccountId Source { get; }
    public AccountId Destination { get; }

    private TransferEndpoints(AccountId source, AccountId destination)
    {
        Source = source;
        Destination = destination;
    }

    public static TransferEndpoints Between(AccountId source, AccountId destination)
    {
        if (source is null) throw new ArgumentNullException(nameof(source));
        if (destination is null) throw new ArgumentNullException(nameof(destination));
        if (source.Equals(destination))
            throw new ArgumentException("Source and destination accounts must differ.");
        return new TransferEndpoints(source, destination);
    }
}
