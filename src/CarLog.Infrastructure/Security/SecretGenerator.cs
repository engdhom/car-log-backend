using System.Buffers.Text;
using System.Security.Cryptography;
using CarLog.Application.Abstractions.Security;

namespace CarLog.Infrastructure.Security;

/// <summary>
/// <see cref="ISecretGenerator"/> based on <see cref="RandomNumberGenerator"/>.
/// </summary>
internal sealed class SecretGenerator : ISecretGenerator
{
    /// <summary>Number of random bytes in a refresh token (256 bits).</summary>
    private const int RefreshTokenByteCount = 32;

    /// <inheritdoc />
    public string GenerateOneTimeCode() =>
        // Uniform number from 0 to 99,999,999, padded to 8 digits
        RandomNumberGenerator.GetInt32(0, 100_000_000).ToString("D8");

    /// <inheritdoc />
    public string GenerateRefreshToken() =>
        // Random bytes encoded as URL-safe Base64
        Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(RefreshTokenByteCount));
}
