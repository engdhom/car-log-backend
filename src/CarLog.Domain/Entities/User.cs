using CarLog.Domain.Common;
using CarLog.Domain.Enums;

namespace CarLog.Domain.Entities;

/// <summary>
/// An individual user who signs in with an email and a password after confirming the email.
/// </summary>
public sealed class User : BaseEntity
{
    /// <summary>Used by EF Core.</summary>
    private User()
    {
    }

    /// <summary>The full name, already trimmed and cleaned.</summary>
    public string FullName { get; private set; } = string.Empty;

    /// <summary>The sign-in email, trimmed and lower-cased; not editable (D-11).</summary>
    public string Email { get; private set; } = string.Empty;

    /// <summary>When the email was confirmed (UTC); null means not confirmed, so no sign-in (D-6).</summary>
    public DateTime? EmailConfirmedAt { get; private set; }

    /// <summary>The password hash; the password itself is never stored.</summary>
    public string PasswordHash { get; private set; } = string.Empty;

    /// <summary>The mobile number in E.164 format, or null (D-13).</summary>
    public string? PhoneNumber { get; private set; }

    /// <summary>The gender, or null for not specified (D-14).</summary>
    public Gender? Gender { get; private set; }

    /// <summary>The chosen country, or null.</summary>
    public Guid? CountryId { get; private set; }

    /// <summary>The chosen region, or null; requires a country.</summary>
    public Guid? RegionId { get; private set; }

    /// <summary>The chosen city, or null; requires a region.</summary>
    public Guid? CityId { get; private set; }

    /// <summary>True when the email has been confirmed.</summary>
    public bool IsEmailConfirmed => EmailConfirmedAt is not null;

    /// <summary>Creates a new unconfirmed user (FR-1).</summary>
    public static User Register(string fullName, string email, string passwordHash) => new()
    {
        FullName = fullName,
        Email = email,
        PasswordHash = passwordHash
    };

    /// <summary>Replaces the name and password when an unconfirmed email registers again (D-4, D-30).</summary>
    public void ReplaceRegistration(string fullName, string passwordHash)
    {
        FullName = fullName;
        PasswordHash = passwordHash;
    }

    /// <summary>Marks the email as confirmed (FR-2); keeps the first confirmation time.</summary>
    public void ConfirmEmail(DateTime now) => EmailConfirmedAt ??= now;

    /// <summary>Sets a new password; a reset code proves the email, so it also confirms it (D-21).</summary>
    public void ResetPassword(string passwordHash, DateTime now)
    {
        PasswordHash = passwordHash;
        ConfirmEmail(now);
    }

    /// <summary>Replaces the editable profile data (FR-6).</summary>
    public void UpdateProfile(
        string fullName,
        Guid? countryId,
        Guid? regionId,
        Guid? cityId,
        string? phoneNumber,
        Gender? gender)
    {
        FullName = fullName;
        CountryId = countryId;
        RegionId = regionId;
        CityId = cityId;
        PhoneNumber = phoneNumber;
        Gender = gender;
    }
}
