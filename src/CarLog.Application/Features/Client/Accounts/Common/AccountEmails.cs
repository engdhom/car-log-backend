using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Accounts.Common;

/// <summary>
/// Arabic subjects and bodies of the account emails (D-16). No email contains a link or a password.
/// </summary>
internal static class AccountEmails
{
    /// <summary>Subject of the code email for the purpose (FR-2, FR-7).</summary>
    public static string CodeSubject(OneTimeCodePurpose purpose) => purpose switch
    {
        OneTimeCodePurpose.EmailConfirmation => "رمز تأكيد بريدك الإلكتروني في CarLog",
        _ => "رمز استعادة كلمة المرور في CarLog"
    };

    /// <summary>Body of the code email: the code, its validity and the ignore sentence (FR-2, FR-7).</summary>
    public static string CodeBody(OneTimeCodePurpose purpose, string code, TimeSpan lifetime)
    {
        var minutes = (int)Math.Ceiling(lifetime.TotalMinutes);

        return purpose switch
        {
            OneTimeCodePurpose.EmailConfirmation =>
                $"رمز تأكيد بريدك الإلكتروني: {code}\n\nالرمز صالح لمدة {minutes} دقائق.\n\nإذا لم تطلب هذا الرمز فتجاهل هذه الرسالة.",
            _ =>
                $"رمز استعادة كلمة المرور: {code}\n\nالرمز صالح لمدة {minutes} دقائق.\n\nإذا لم تطلب هذا فتجاهل هذه الرسالة، فكلمة مرورك لم تتغير."
        };
    }

    /// <summary>Subject of the password change notice (D-22).</summary>
    public const string PasswordChangedSubject = "تم تغيير كلمة المرور في CarLog";

    /// <summary>Body of the password change notice, with the support email from configuration (D-22, D-24).</summary>
    public static string PasswordChangedBody(string supportEmail) =>
        $"تم تغيير كلمة مرور حسابك في CarLog.\n\nإذا لم تقم بذلك فتواصل معنا على {supportEmail}";
}
