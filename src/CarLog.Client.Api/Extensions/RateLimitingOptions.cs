namespace CarLog.Client.Api.Extensions;

/// <summary>
/// Per-IP limit of the anonymous account routes, bound from the "RateLimiting" section (Q-24).
/// </summary>
public sealed class RateLimitingOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "RateLimiting";

    /// <summary>Requests allowed per IP address in one window.</summary>
    public int PermitLimit { get; init; } = 30;

    /// <summary>The length of one window.</summary>
    public TimeSpan Window { get; init; } = TimeSpan.FromMinutes(1);
}
