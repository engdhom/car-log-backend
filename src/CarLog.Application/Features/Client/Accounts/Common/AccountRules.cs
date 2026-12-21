namespace CarLog.Application.Features.Client.Accounts.Common;

/// <summary>
/// Fixed counts and lengths of the account feature; durations live in <see cref="AccountOptions"/>.
/// </summary>
internal static class AccountRules
{
    /// <summary>At most 5 codes per user and purpose in the window (D-1, D-34).</summary>
    public const int MaxCodesPerWindow = 5;

    /// <summary>Failed sign-ins that lock an email (D-7).</summary>
    public const int MaxFailedSignIns = 5;

    /// <summary>Password length limits in Unicode code points (D-37).</summary>
    public const int MinPasswordLength = 8;

    /// <summary>Password length limits in Unicode code points (D-37, D-42).</summary>
    public const int MaxPasswordLength = 128;
}
