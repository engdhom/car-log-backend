using System.Security.Claims;
using System.Text;
using CarLog.Application.Abstractions.Security;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace CarLog.Infrastructure.Security;

/// <summary>
/// <see cref="IAccessTokenIssuer"/> that signs JWTs with HS256.
/// </summary>
internal sealed class JwtAccessTokenIssuer(IOptions<JwtOptions> options, TimeProvider timeProvider) : IAccessTokenIssuer
{
    /// <summary>The token handler; thread-safe and reusable.</summary>
    private readonly JsonWebTokenHandler tokenHandler = new();

    /// <inheritdoc />
    public AccessToken Issue(Guid userId)
    {
        var settings = options.Value;
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var expiresAt = now.AddMinutes(settings.AccessTokenLifetimeMinutes);

        // Only the user id is carried; everything else is read from the database when needed
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([new Claim(JwtRegisteredClaimNames.Sub, userId.ToString())]),
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey)),
                SecurityAlgorithms.HmacSha256)
        };

        return new AccessToken(tokenHandler.CreateToken(descriptor), expiresAt);
    }
}
