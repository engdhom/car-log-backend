namespace CarLog.Infrastructure.Security;

/// <summary>
/// Server secrets for hashing, bound from the "Security" configuration section.
/// </summary>
public sealed class SecurityOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Security";

    /// <summary>Key for HMAC hashing of one-time codes and refresh tokens; at least 32 characters.</summary>
    public string SecretHashKey { get; init; } = string.Empty;
}
