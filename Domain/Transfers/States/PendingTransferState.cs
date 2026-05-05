using MoneyTransfer.Domain.Approval;

namespace MoneyTransfer.Domain.Transfers.States;

/// <summary>
/// Initial state for transfers requiring approval, before any approval has been collected.
/// </summary>
public sealed class PendingTransferState : TransferState
{
    public override string Name => "Pending";
    public override bool IsTerminal => false;
    public override bool IsActive => true;

    public override TransferState Approve(EmployeeId employee, ApprovalProgress newProgress) =>
        newProgress.IsFullyApproved
            ? new ApprovedTransferState()
            : new PartiallyApprovedTransferState();

    public override TransferState Reject(EmployeeId employee) => new RejectedTransferState(employee);
    public override TransferState Expire() => new ExpiredTransferState();
}
