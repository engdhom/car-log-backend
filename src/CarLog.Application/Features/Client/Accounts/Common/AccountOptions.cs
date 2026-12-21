namespace CarLog.Application.Features.Client.Accounts.Common;

/// <summary>
/// Durations of the account feature, bound from the "Account" configuration section.
/// The defaults are the analyst decisions; a test environment may shorten them (Q-14).
/// </summary>
public sealed class AccountOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Account";

    /// <summary>How long a one-time code is valid (D-1).</summary>
    public TimeSpan CodeLifetime { get; init; } = TimeSpan.FromMinutes(10);

    /// <summary>Wait before a new code can be requested (D-1).</summary>
    public TimeSpan CodeResendCooldown { get; init; } = TimeSpan.FromSeconds(120);

    /// <summary>The window of the hourly code limit (D-1, D-34).</summary>
    public TimeSpan CodeLimitWindow { get; init; } = TimeSpan.FromHours(1);

    /// <summary>How long a refresh token is valid (D-8).</summary>
    public TimeSpan RefreshTokenLifetime { get; init; } = TimeSpan.FromDays(30);

    /// <summary>The span the failed sign-ins must fit in, and the lock length (D-7).</summary>
    public TimeSpan SignInLockWindow { get; init; } = TimeSpan.FromMinutes(15);
}
