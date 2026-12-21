using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Domain.Entities;
using Microsoft.Extensions.Options;

namespace CarLog.Application.Tests.Support;

/// <summary>Shared values for the account tests.</summary>
internal static class TestData
{
    public static readonly DateTime Now = new(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc);

    public const string Email = "ali@carlog.test";

    public const string Password = "Qa-Pass-2026";

    /// <summary>The analyst defaults: 10 min code, 120 s cooldown, 1 h window, 30 days, 15 min lock.</summary>
    public static IOptions<AccountOptions> DefaultAccountOptions() => Options.Create(new AccountOptions());

    public static User UnconfirmedUser() => User.Register("علي أحمد", Email, "PASSWORD-HASH");

    public static User ConfirmedUser()
    {
        var user = UnconfirmedUser();
        user.ConfirmEmail(Now.AddDays(-1));

        return user;
    }

    /// <summary>Runs the call and returns the business error it throws.</summary>
    public static async Task<Common.Errors.AppException> ThrowsAppException(Func<Task> call) =>
        await Assert.ThrowsAsync<Common.Errors.AppException>(call);
}
