using System;
using MoneyTransfer.Domain.Approval;

namespace MoneyTransfer.Domain.Transfers.States;

public sealed class RejectedTransferState : TransferState
{
    public EmployeeId RejectedBy { get; }

    public RejectedTransferState(EmployeeId rejectedBy)
    {
        RejectedBy = rejectedBy ?? throw new ArgumentNullException(nameof(rejectedBy));
    }

    public override string Name => "Rejected";
    public override bool IsTerminal => true;
}
