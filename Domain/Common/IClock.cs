using System;

namespace MoneyTransfer.Domain.Common;

/// <summary>
/// Abstraction over the system clock so that expiration logic
/// (which is time-driven) is fully testable.
/// </summary>
public interface IClock
{
    DateTime UtcNow { get; }
}

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
