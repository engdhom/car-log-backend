using CarLog.Domain.Entities;
using CarLog.Domain.Enums;

namespace CarLog.Domain.Tests.Entities;

/// <summary>Registration, confirmation, password reset and profile of a user (FR-1, FR-2, FR-6, FR-7).</summary>
public sealed class UserTests
{
    private static readonly DateTime Now = new(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void A_registered_user_is_not_confirmed()
    {
        var user = User.Register("علي أحمد", "ali@carlog.test", "HASH");

        Assert.False(user.IsEmailConfirmed);
        Assert.Equal("ali@carlog.test", user.Email);
    }

    [Fact]
    public void Confirming_twice_keeps_the_first_time()
    {
        var user = User.Register("علي أحمد", "ali@carlog.test", "HASH");

        user.ConfirmEmail(Now);
        user.ConfirmEmail(Now.AddHours(1));

        Assert.Equal(Now, user.EmailConfirmedAt);
    }

    [Fact]
    public void Replacing_the_registration_changes_name_and_password_only()
    {
        var user = User.Register("علي أحمد", "ali@carlog.test", "OLD");

        user.ReplaceRegistration("Ali Ahmed", "NEW");

        Assert.Equal("Ali Ahmed", user.FullName);
        Assert.Equal("NEW", user.PasswordHash);
        Assert.Equal("ali@carlog.test", user.Email);
        Assert.False(user.IsEmailConfirmed);
    }

    [Fact]
    public void Resetting_the_password_also_confirms_the_email_D21()
    {
        var user = User.Register("علي أحمد", "ali@carlog.test", "OLD");

        user.ResetPassword("NEW", Now);

        Assert.Equal("NEW", user.PasswordHash);
        Assert.True(user.IsEmailConfirmed);
        Assert.Equal(Now, user.EmailConfirmedAt);
    }

    [Fact]
    public void Updating_the_profile_replaces_every_field()
    {
        var user = User.Register("علي أحمد", "ali@carlog.test", "HASH");
        var countryId = Guid.NewGuid();
        var regionId = Guid.NewGuid();

        user.UpdateProfile("علي", countryId, regionId, null, "+966512345678", Gender.Male);
        user.UpdateProfile("علي", null, null, null, null, null);

        Assert.Null(user.CountryId);
        Assert.Null(user.RegionId);
        Assert.Null(user.PhoneNumber);
        Assert.Null(user.Gender);
    }
}
