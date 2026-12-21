namespace CarLog.Application.Abstractions.Security;

/// <summary>
/// Hashes short-lived secrets (one-time codes and refresh tokens) with a server key,
/// so a leaked database does not reveal them.
/// </summary>
public interface ISecretHasher
{
    /// <summary>Returns the hash of the secret, always the same for the same secret.</summary>
    string Hash(string secret);

    /// <summary>Returns true when the secret matches the hash, compared in constant time.</summary>
    bool Matches(string secretHash, string secret);
}
