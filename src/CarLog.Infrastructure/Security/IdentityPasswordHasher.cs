using Microsoft.AspNetCore.Identity;
using IApplicationPasswordHasher = CarLog.Application.Abstractions.Security.IPasswordHasher;

namespace CarLog.Infrastructure.Security;

/// <summary>
/// <see cref="IApplicationPasswordHasher"/> backed by the ASP.NET Core Identity hasher (PBKDF2, salted).
/// Only the hasher is used, not the rest of Identity.
/// </summary>
internal sealed class IdentityPasswordHasher : IApplicationPasswordHasher
{
    /// <summary>The Identity hasher; it ignores the user argument.</summary>
    private readonly PasswordHasher<object> identityHasher = new();

    /// <summary>Placeholder user, because the Identity API requires one.</summary>
    private static readonly object NoUser = new();

    /// <inheritdoc />
    public string Hash(string password) => identityHasher.HashPassword(NoUser, password);

    /// <inheritdoc />
    public bool Verify(string passwordHash, string password)
    {
        // Both a plain success and a success that suggests rehashing count as a match
        var result = identityHasher.VerifyHashedPassword(NoUser, passwordHash, password);

        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
