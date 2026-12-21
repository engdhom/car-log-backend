using System.Security.Cryptography;
using System.Text;
using CarLog.Application.Abstractions.Security;
using Microsoft.Extensions.Options;

namespace CarLog.Infrastructure.Security;

/// <summary>
/// <see cref="ISecretHasher"/> using HMAC-SHA256 with the server key, so an 8-digit code
/// cannot be brute-forced from a leaked hash without the key.
/// </summary>
internal sealed class HmacSecretHasher(IOptions<SecurityOptions> options) : ISecretHasher
{
    /// <summary>The HMAC key bytes.</summary>
    private readonly byte[] key = Encoding.UTF8.GetBytes(options.Value.SecretHashKey);

    /// <inheritdoc />
    public string Hash(string secret) =>
        // HMAC-SHA256 as upper-case hex (64 characters)
        Convert.ToHexString(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(secret)));

    /// <inheritdoc />
    public bool Matches(string secretHash, string secret) =>
        // Constant-time comparison so timing does not leak how many characters match
        CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(Hash(secret)),
            Encoding.ASCII.GetBytes(secretHash));
}
