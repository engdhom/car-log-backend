namespace CarLog.Application.Abstractions.Security;

/// <summary>
/// Creates random secrets with a cryptographic random number generator.
/// </summary>
public interface ISecretGenerator
{
    /// <summary>Returns a one-time code of exactly 8 digits (D-1).</summary>
    string GenerateOneTimeCode();

    /// <summary>Returns a random refresh token that is safe to put in JSON.</summary>
    string GenerateRefreshToken();
}
