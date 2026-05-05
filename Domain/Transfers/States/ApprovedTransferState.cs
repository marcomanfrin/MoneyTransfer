namespace MoneyTransfer.Domain.Transfers.States;

/// <summary>
/// Fully approved (manually or automatically). Can be executed or can still expire.
/// </summary>
public sealed class ApprovedTransferState : TransferState
{
    public override string Name => "Approved";
    public override bool IsTerminal => false;
    public override bool IsActive => true;

    public override TransferState Execute() => new ExecutedTransferState();
    public override TransferState Expire() => new ExpiredTransferState();
}
