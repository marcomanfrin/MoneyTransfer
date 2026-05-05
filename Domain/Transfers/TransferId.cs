using System;
using MoneyTransfer.Domain.Common;

namespace MoneyTransfer.Domain.Transfers;

public sealed class TransferId : TypedId<TransferId>
{
    public TransferId(Guid value) : base(value) { }

    public static TransferId New() => new(Guid.NewGuid());
    public static TransferId From(Guid value) => new(value);
}
