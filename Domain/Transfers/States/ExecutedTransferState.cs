namespace MoneyTransfer.Domain.Transfers.States;

public sealed class ExecutedTransferState : TransferState
{
    public override string Name => "Executed";
    public override bool IsTerminal => true;
}
