using System;
using MoneyTransfer.Domain.Accounts;
using MoneyTransfer.Domain.Approval;
using MoneyTransfer.Domain.Common;
using MoneyTransfer.Domain.Money;
using MoneyTransfer.Domain.Transfers;

var clock = new SystemClock();

var amount = Money.Of(1500.50m, Currency.Of("EUR"));
var endpoints = TransferEndpoints.Between(AccountId.New(), AccountId.New());
var expiration = ExpirationTimestamp.At(DateTime.UtcNow.AddHours(24));

// --- Scenario 1: requires two employee approvals -------------------------
var transfer = Transfer.Initiate(amount, endpoints, expiration, ApprovalPolicy.RequiresTwoEmployees(), clock);
Console.WriteLine($"[1] Created: {transfer.State} ({transfer.Amount}) id={transfer.Id.Value}");

transfer.ApproveBy(EmployeeId.New());
Console.WriteLine($"[1] After 1st approval: {transfer.State}");

transfer.ApproveBy(EmployeeId.New());
Console.WriteLine($"[1] After 2nd approval: {transfer.State}");

transfer.Execute();
Console.WriteLine($"[1] After execution: {transfer.State}");

// --- Scenario 2: auto-approved -------------------------------------------
var auto = Transfer.Initiate(
    Money.Of(50m, Currency.Of("USD")),
    TransferEndpoints.Between(AccountId.New(), AccountId.New()),
    ExpirationTimestamp.At(DateTime.UtcNow.AddMinutes(5)),
    ApprovalPolicy.Auto(),
    clock);
Console.WriteLine($"[2] Auto-approved on creation: {auto.State}");
auto.Execute();
Console.WriteLine($"[2] Executed: {auto.State}");

// --- Scenario 3: rejection ------------------------------------------------
var rejected = Transfer.Initiate(
    Money.Of(10m, Currency.Of("GBP")),
    TransferEndpoints.Between(AccountId.New(), AccountId.New()),
    ExpirationTimestamp.At(DateTime.UtcNow.AddHours(1)),
    ApprovalPolicy.RequiresTwoEmployees(),
    clock);
rejected.RejectBy(EmployeeId.New());
Console.WriteLine($"[3] Rejected: {rejected.State}");

// --- Scenario 4: invalid transition raises a clear exception -------------
try
{
    rejected.Execute();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"[4] Caught expected: {ex.Message}");
}
