using System;
using MoneyTransfer.Domain.Common;

namespace MoneyTransfer.Domain.Approval;

public sealed class EmployeeId : TypedId<EmployeeId>
{
    public EmployeeId(Guid value) : base(value) { }

    public static EmployeeId New() => new(Guid.NewGuid());
    public static EmployeeId From(Guid value) => new(value);
}
