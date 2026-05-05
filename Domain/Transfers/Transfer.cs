using System;
using MoneyTransfer.Domain.Approval;
using MoneyTransfer.Domain.Common;
using MoneyTransfer.Domain.Transfers.States;
using MoneyValue = MoneyTransfer.Domain.Money.Money;

namespace MoneyTransfer.Domain.Transfers;

/// <summary>
/// Aggregate root representing a money transfer.
///
/// Invariants enforced by this class:
///  - Amount is strictly positive (zero-valued transfers are meaningless).
///  - Source and destination accounts differ.
///  - Expiration is a UTC instant strictly in the future at creation time.
///  - State transitions go only through the dedicated methods; the state
///    object itself decides which transitions are legal.
///  - Expiration is checked transparently before every action and can also
///    be triggered explicitly.
/// </summary>
public sealed class Transfer
{
    private readonly IClock _clock;
    private TransferState _state;
    private ApprovalProgress _approvalProgress;

    public TransferId Id { get; }
    public MoneyValue Amount { get; }
    public TransferEndpoints Endpoints { get; }
    public ExpirationTimestamp Expiration { get; }
    public ApprovalPolicy Policy { get; }

    public TransferState State => _state;
    public ApprovalProgress ApprovalProgress => _approvalProgress;

    public bool IsExpired => _state is ExpiredTransferState;
    public bool IsExecuted => _state is ExecutedTransferState;
    public bool IsRejected => _state is RejectedTransferState;
    public bool IsFullyApproved => _state is ApprovedTransferState;

    private Transfer(
        TransferId id,
        MoneyValue amount,
        TransferEndpoints endpoints,
        ExpirationTimestamp expiration,
        ApprovalPolicy policy,
        IClock clock)
    {
        _clock = clock;
        Id = id;
        Amount = amount;
        Endpoints = endpoints;
        Expiration = expiration;
        Policy = policy;
        _approvalProgress = policy.InitialProgress();

        // Initial state derives from the policy: an auto-approved transfer
        // starts directly in "Approved", a manual one starts in "Pending".
        _state = _approvalProgress.IsAutoApproved
            ? new ApprovedTransferState()
            : new PendingTransferState();
    }

    public static Transfer Initiate(
        MoneyValue amount,
        TransferEndpoints endpoints,
        ExpirationTimestamp expiration,
        ApprovalPolicy policy,
        IClock clock)
    {
        if (amount is null) throw new ArgumentNullException(nameof(amount));
        if (endpoints is null) throw new ArgumentNullException(nameof(endpoints));
        if (expiration is null) throw new ArgumentNullException(nameof(expiration));
        if (policy is null) throw new ArgumentNullException(nameof(policy));
        if (clock is null) throw new ArgumentNullException(nameof(clock));

        if (!amount.IsPositive)
            throw new ArgumentException("Transfer amount must be positive.", nameof(amount));

        if (expiration.HasPassed(clock.UtcNow))
            throw new ArgumentException("Expiration must be in the future.", nameof(expiration));

        return new Transfer(TransferId.New(), amount, endpoints, expiration, policy, clock);
    }

    /// <summary>
    /// Approves this transfer on behalf of the given employee.
    /// Returns silently if the operation is performed; throws if the current
    /// state forbids approval.
    /// </summary>
    public void ApproveBy(EmployeeId employee)
    {
        if (employee is null) throw new ArgumentNullException(nameof(employee));

        if (TryAutoExpire()) return;

        var newProgress = _approvalProgress.AddApproval(employee);
        var newState = _state.Approve(employee, newProgress);

        _approvalProgress = newProgress;
        _state = newState;
    }

    public void RejectBy(EmployeeId employee)
    {
        if (employee is null) throw new ArgumentNullException(nameof(employee));

        if (TryAutoExpire()) return;

        _state = _state.Reject(employee);
    }

    /// <summary>
    /// Attempts to execute the transfer.
    /// As required by the spec, expiration may happen during the execution
    /// attempt itself, so we re-check at every step.
    /// </summary>
    public void Execute()
    {
        if (TryAutoExpire()) return;

        // The state decides whether execution is currently allowed.
        var nextState = _state.Execute();

        // Expiration may have happened *during* the attempt: re-check
        // before committing the new state. If time passed, prefer Expired.
        if (Expiration.HasPassed(_clock.UtcNow))
        {
            _state = new ExpiredTransferState();
            return;
        }

        _state = nextState;
    }

    /// <summary>
    /// Explicit expiration check, e.g. invoked by a scheduler.
    /// No-op if the transfer is already in a terminal state.
    /// </summary>
    public void CheckExpiration()
    {
        TryAutoExpire();
    }

    private bool TryAutoExpire()
    {
        if (_state.IsTerminal) return _state is ExpiredTransferState;

        if (Expiration.HasPassed(_clock.UtcNow))
        {
            _state = _state.Expire();
            return true;
        }

        return false;
    }
}
