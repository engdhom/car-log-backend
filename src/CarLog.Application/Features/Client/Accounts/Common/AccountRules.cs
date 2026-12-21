namespace CarLog.Application.Features.Client.Accounts.Common;

/// <summary>
/// Fixed business limits of the account feature, from the analyst decisions.
/// </summary>
internal static class AccountRules
{
    /// <summary>A one-time code is valid for 10 minutes (D-1).</summary>
    public static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(10);

    /// <summary>A new code can be requested 120 seconds after the previous one (D-1).</summary>
    public static readonly TimeSpan CodeResendCooldown = TimeSpan.FromSeconds(120);

    /// <summary>The window of the hourly code limit (D-1).</summary>
    public static readonly TimeSpan CodeLimitWindow = TimeSpan.FromHours(1);

    /// <summary>At most 5 codes per user and purpose in the window (D-1, D-34).</summary>
    public const int MaxCodesPerWindow = 5;

    /// <summary>A refresh token is valid for 30 days (D-8).</summary>
    public static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(30);

    /// <summary>Failed sign-ins that lock an email (D-7).</summary>
    public const int MaxFailedSignIns = 5;

    /// <summary>The span the failed sign-ins must fit in, and the lock length (D-7).</summary>
    public static readonly TimeSpan SignInLockWindow = TimeSpan.FromMinutes(15);

    /// <summary>Password length limits in Unicode code points (D-37).</summary>
    public const int MinPasswordLength = 8;

    /// <summary>Password length limits in Unicode code points (D-37, D-42).</summary>
    public const int MaxPasswordLength = 128;
}
