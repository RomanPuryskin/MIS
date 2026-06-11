using System;

namespace MedInfoSystem.Core.Security;

public sealed class SessionSecurityOptions
{
    public TimeSpan IdleTimeout { get; init; } = TimeSpan.FromMinutes(15);
    public TimeSpan IdleWarningBeforeTimeout { get; init; } = TimeSpan.FromMinutes(2);
    public TimeSpan AbsoluteTimeout { get; init; } = TimeSpan.FromHours(8);
    public TimeSpan FreshAuthenticationWindow { get; init; } = TimeSpan.FromMinutes(15);
    public int MaxFailedLoginAttempts { get; init; } = 5;
    public TimeSpan FailedLoginLockout { get; init; } = TimeSpan.FromMinutes(15);
}
