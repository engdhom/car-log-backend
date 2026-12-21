namespace CarLog.Infrastructure.Security;

/// <summary>
/// Access token settings, bound from the "Jwt" configuration section.
/// Shared by the issuer and by the API that validates the tokens.
/// </summary>
public sealed class JwtOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Jwt";

    /// <summary>The token issuer.</summary>
    public string Issuer { get; init; } = string.Empty;

    /// <summary>The token audience.</summary>
    public string Audience { get; init; } = string.Empty;

    /// <summary>The HS256 signing key; at least 32 characters.</summary>
    public string SigningKey { get; init; } = string.Empty;

    /// <summary>Access token lifetime in minutes; 60 by decision D-8.</summary>
    public int AccessTokenLifetimeMinutes { get; init; } = 60;
}
