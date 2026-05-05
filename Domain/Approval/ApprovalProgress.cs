using System;
using System.Collections.Generic;
using System.Linq;

namespace MoneyTransfer.Domain.Approval;

/// <summary>
/// Tracks the progress of approvals for a transfer.
/// Immutable: each approval returns a new instance.
/// Encapsulates the rule "the same employee cannot approve twice"
/// and the rule about how many approvals are needed.
/// </summary>
public sealed class ApprovalProgress
{
    private readonly IReadOnlyList<EmployeeId> _approvers;

    public int RequiredApprovals { get; }
    public bool IsAutoApproved { get; }

    public IReadOnlyList<EmployeeId> Approvers => _approvers;
    public int CollectedApprovals => _approvers.Count;
    public bool IsFullyApproved => IsAutoApproved || CollectedApprovals >= RequiredApprovals;
    public bool IsPartiallyApproved => !IsAutoApproved && CollectedApprovals > 0 && !IsFullyApproved;
    public bool IsAwaitingFirstApproval => !IsAutoApproved && CollectedApprovals == 0;

    private ApprovalProgress(int requiredApprovals, IReadOnlyList<EmployeeId> approvers, bool isAutoApproved)
    {
        RequiredApprovals = requiredApprovals;
        _approvers = approvers;
        IsAutoApproved = isAutoApproved;
    }

    internal static ApprovalProgress AutoApproved() =>
        new(requiredApprovals: 0, approvers: Array.Empty<EmployeeId>(), isAutoApproved: true);

    internal static ApprovalProgress AwaitingTwoApprovals() =>
        new(requiredApprovals: 2, approvers: Array.Empty<EmployeeId>(), isAutoApproved: false);

    public ApprovalProgress AddApproval(EmployeeId employee)
    {
        if (employee is null) throw new ArgumentNullException(nameof(employee));
        if (IsAutoApproved)
            throw new InvalidOperationException("Auto-approved transfers do not accept manual approvals.");
        if (IsFullyApproved)
            throw new InvalidOperationException("Transfer is already fully approved.");
        if (_approvers.Any(a => a.Equals(employee)))
            throw new InvalidOperationException("The same employee cannot approve a transfer twice.");

        var newApprovers = _approvers.Concat(new[] { employee }).ToList().AsReadOnly();
        return new ApprovalProgress(RequiredApprovals, newApprovers, isAutoApproved: false);
    }
}
