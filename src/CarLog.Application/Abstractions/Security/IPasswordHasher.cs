namespace CarLog.Application.Abstractions.Security;

/// <summary>
/// Hashes passwords with a slow salted algorithm and checks them later.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>Returns the hash to store; the password itself is never stored.</summary>
    string Hash(string password);

    /// <summary>Returns true when the password matches the stored hash.</summary>
    bool Verify(string passwordHash, string password);
}
