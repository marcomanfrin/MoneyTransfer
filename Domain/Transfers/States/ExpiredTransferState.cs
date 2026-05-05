namespace MoneyTransfer.Domain.Transfers.States;

public sealed class ExpiredTransferState : TransferState
{
    public override string Name => "Expired";
    public override bool IsTerminal => true;
}
