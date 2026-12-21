namespace CarLog.Application.Features.Client.Accounts.Common;

/// <summary>
/// Support contact details, bound from the "Support" configuration section (D-24).
/// </summary>
public sealed class SupportOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Support";

    /// <summary>The support email shown in the password change notice.</summary>
    public string Email { get; init; } = string.Empty;
}
