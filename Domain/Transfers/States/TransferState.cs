using System;
using MoneyTransfer.Domain.Approval;

namespace MoneyTransfer.Domain.Transfers.States;

/// <summary>
/// Base class for transfer states. Each state knows which transitions
/// it allows and rejects the others by default with a clear exception.
/// This avoids switch-on-enum logic and keeps state behavior cohesive.
/// </summary>
public abstract class TransferState
{
    public abstract string Name { get; }

    /// <summary>True only for states that may still progress (Pending, PartiallyApproved, Approved).</summary>
    public virtual bool IsTerminal => true;

    /// <summary>States that look "alive" from a workflow perspective.</summary>
    public virtual bool IsActive => false;

    public virtual TransferState Approve(EmployeeId employee, ApprovalProgress _) =>
        throw InvalidTransition(nameof(Approve));

    public virtual TransferState Reject(EmployeeId employee) =>
        throw InvalidTransition(nameof(Reject));

    public virtual TransferState Execute() =>
        throw InvalidTransition(nameof(Execute));

    public virtual TransferState Expire() =>
        throw InvalidTransition(nameof(Expire));

    protected InvalidOperationException InvalidTransition(string operation) =>
        new($"Operation '{operation}' is not allowed on a transfer in state '{Name}'.");

    public override string ToString() => Name;
}
