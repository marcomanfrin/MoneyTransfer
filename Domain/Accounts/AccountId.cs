using System;
using MoneyTransfer.Domain.Common;

namespace MoneyTransfer.Domain.Accounts;

public sealed class AccountId : TypedId<AccountId>
{
    public AccountId(Guid value) : base(value) { }

    public static AccountId New() => new(Guid.NewGuid());
    public static AccountId From(Guid value) => new(value);
}
