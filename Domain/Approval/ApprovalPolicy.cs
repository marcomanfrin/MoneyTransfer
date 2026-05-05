using System;

namespace MoneyTransfer.Domain.Approval;

/// <summary>
/// Determines how a transfer reaches the "approved" condition.
/// Decided by the outer caller at creation time and never mutated.
/// </summary>
public abstract class ApprovalPolicy
{
    /// <summary>
    /// Builds the initial approval progress consistent with this policy.
    /// </summary>
    public abstract ApprovalProgress InitialProgress();

    public static ApprovalPolicy Auto() => new AutoApprovalPolicy();

    public static ApprovalPolicy RequiresTwoEmployees() =>
        new TwoEmployeeApprovalPolicy();
}

internal sealed class AutoApprovalPolicy : ApprovalPolicy
{
    public override ApprovalProgress InitialProgress() => ApprovalProgress.AutoApproved();
}

internal sealed class TwoEmployeeApprovalPolicy : ApprovalPolicy
{
    public override ApprovalProgress InitialProgress() =>
        ApprovalProgress.AwaitingTwoApprovals();
}
