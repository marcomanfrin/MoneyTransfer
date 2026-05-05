# Money Transfer

A small C# domain model for money transfers, written in a Domain-Driven Design style inspired by Zoran Horvat. The whole codebase was produced from a **single prompt** to Claude (chat, not Claude Code) with minimal effort, in response to [this Zoran Horvat video](https://www.youtube.com/watch?v=cPoEFM1AKE4) — to show that with the right prompt, AI can write genuinely good code.

- The original prompt is preserved in [`prompt.md`](./prompt.md).
- Zoran's video summary is available [`here`](./zoran_thesis.md)
- My final thoughts against what Zoran argued in his video are explained in [`this file`](./final_thought.md)

## What it models

A `Transfer` moves a positive amount of money in some ISO-4217 currency between two accounts. It can be auto-approved, or require approval by two distinct employees. It can be partially approved, fully approved, executed, rejected, or expired — and expiration can strike at any moment, including mid-execution.

## Design choices

- **No primitive obsession.** Every domain concept has its own type: `Currency`, `Money`, `TransferId`, `AccountId`, `EmployeeId`, `ExpirationTimestamp`, `TransferEndpoints`. A generic `TypedId<TSelf>` makes it a compile error to pass an `AccountId` where a `TransferId` is expected.
- **States as a polymorphic hierarchy, not an enum.** `TransferState` has subclasses `Pending`, `PartiallyApproved`, `Approved`, `Executed`, `Expired`, `Rejected`. Each state knows which transitions it accepts and rejects the rest with a clear `InvalidTransition`. No `switch (status)` scattered across the code — the rule "you can't execute a rejected transfer" lives *inside* `RejectedTransferState`. Adding a state means adding a class, not editing a switch.
- **Approval as a strategy.** `ApprovalPolicy.Auto()` and `ApprovalPolicy.RequiresTwoEmployees()` are two subtypes; the caller picks at construction time. `ApprovalProgress` is immutable and enforces the invariant that the same employee can't approve twice.
- **Centralised expiration via `TryAutoExpire()`.** Called at the start of every operation (approve / reject / execute) *and again inside `Execute()` after the new state is computed*, so expiration mid-execution is handled explicitly. An `IClock` abstraction keeps it testable without touching `DateTime.UtcNow`.
- **Immutable from the outside.** All setters are private; mutations go through domain methods (`ApproveBy`, `RejectBy`, `Execute`, `CheckExpiration`). Construction invariants (positive amount, distinct accounts, future expiration) are enforced by the `Transfer.Initiate` factory.
- **Strict `Money.Round`.** An amount with more decimal places than the currency permits per ISO-4217 makes construction **fail** instead of silently truncating — exactly the kind of bug you don't want in finance.

## Project layout

```
Domain/
├── Accounts/         AccountId
├── Approval/         ApprovalPolicy, ApprovalProgress, EmployeeId
├── Common/           TypedId<TSelf>, IClock
├── Money/            Money, Currency
└── Transfers/        Transfer, TransferId, TransferEndpoints, ExpirationTimestamp
    └── States/       TransferState + Pending/PartiallyApproved/Approved/Executed/Expired/Rejected
Program.cs            Demo: 4 scenarios exercising the aggregate
prompt.md             The original prompt
```

## Running the demo

Requires .NET 10 SDK.

```bash
dotnet run
```

`Program.cs` walks through four scenarios: a two-approver transfer that gets executed, an auto-approved transfer, a rejected transfer, and an attempted invalid transition that raises a clear exception.
