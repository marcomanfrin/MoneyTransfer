using MoneyTransfer.Domain.Approval;

namespace MoneyTransfer.Domain.Transfers.States;

/// <summary>
/// One employee has approved, awaiting the second approval.
/// </summary>
public sealed class PartiallyApprovedTransferState : TransferState
{
    public override string Name => "PartiallyApproved";
    public override bool IsTerminal => false;
    public override bool IsActive => true;

    public override TransferState Approve(EmployeeId employee, ApprovalProgress newProgress) =>
        newProgress.IsFullyApproved
            ? new ApprovedTransferState()
            : new PartiallyApprovedTransferState();

    public override TransferState Reject(EmployeeId employee) => new RejectedTransferState(employee);
    public override TransferState Expire() => new ExpiredTransferState();
}
