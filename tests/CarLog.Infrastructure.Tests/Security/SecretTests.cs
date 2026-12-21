using CarLog.Infrastructure.Security;
using Microsoft.Extensions.Options;

namespace CarLog.Infrastructure.Tests.Security;

/// <summary>Hashing of codes and refresh tokens, and their generation.</summary>
public sealed class HmacSecretHasherTests
{
    private static HmacSecretHasher Hasher(string key = "test-key-that-is-long-enough-for-hmac") =>
        new(Options.Create(new SecurityOptions { SecretHashKey = key }));

    [Fact]
    public void The_same_secret_and_key_give_the_same_64_character_hash()
    {
        var hash = Hasher().Hash("48213907");

        Assert.Equal(Hasher().Hash("48213907"), hash);
        Assert.Equal(64, hash.Length);
        Assert.DoesNotContain("48213907", hash);
    }

    [Fact]
    public void Another_key_gives_another_hash() =>
        Assert.NotEqual(Hasher("key-one").Hash("48213907"), Hasher("key-two").Hash("48213907"));

    [Fact]
    public void Matches_accepts_only_the_right_secret()
    {
        var hasher = Hasher();
        var hash = hasher.Hash("48213907");

        Assert.True(hasher.Matches(hash, "48213907"));
        Assert.False(hasher.Matches(hash, "48213908"));
        Assert.False(hasher.Matches(hash, ""));
    }
}

public sealed class SecretGeneratorTests
{
    private readonly SecretGenerator generator = new();

    [Fact]
    public void One_time_codes_are_always_8_Western_digits_including_leading_zeros()
    {
        var codes = Enumerable.Range(0, 2000).Select(_ => generator.GenerateOneTimeCode()).ToList();

        Assert.All(codes, code => Assert.Matches("^[0-9]{8}$", code));
        Assert.True(codes.Distinct().Count() > 1990);
    }

    [Fact]
    public void Refresh_tokens_are_43_URL_safe_characters_and_unique()
    {
        var tokens = Enumerable.Range(0, 200).Select(_ => generator.GenerateRefreshToken()).ToList();

        // 32 random bytes in Base64Url without padding
        Assert.All(tokens, token => Assert.Matches("^[A-Za-z0-9_-]{43}$", token));
        Assert.Equal(tokens.Count, tokens.Distinct().Count());
    }
}

public sealed class IdentityPasswordHasherTests
{
    private readonly IdentityPasswordHasher hasher = new();

    [Fact]
    public void A_hash_is_salted_and_verifies_only_the_same_password()
    {
        const string password = " Ab١۲ـَ x ";
        var first = hasher.Hash(password);
        var second = hasher.Hash(password);

        Assert.NotEqual(first, second);
        Assert.True(hasher.Verify(first, password));
        Assert.False(hasher.Verify(first, password.Trim()));
        Assert.False(hasher.Verify(first, "Ab12 x"));
    }

    [Fact]
    public void Case_matters() =>
        Assert.False(hasher.Verify(hasher.Hash("Qa-Pass-2026"), "qa-pass-2026"));
}
