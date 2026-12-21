using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Accounts.Common.ProfileReader;

/// <summary>
/// The profile as shown on the profile page; returned by reading and by saving it (FR-5, FR-6).
/// </summary>
/// <param name="FullName">The full name.</param>
/// <param name="Email">The sign-in email, read only (D-11).</param>
/// <param name="Country">The chosen country, or null.</param>
/// <param name="Region">The chosen region, or null.</param>
/// <param name="City">The chosen city, or null.</param>
/// <param name="PhoneNumber">The mobile number in E.164, or null.</param>
/// <param name="Gender">The gender, or null.</param>
/// <param name="CompletedOptionalCount">How many optional fields are filled (D-36).</param>
/// <param name="TotalOptionalCount">5, or 3 when the chosen country has no regions (D-36).</param>
public sealed record ProfileOutDto(
    string FullName,
    string Email,
    LocationOutDto? Country,
    LocationOutDto? Region,
    LocationOutDto? City,
    string? PhoneNumber,
    Gender? Gender,
    int CompletedOptionalCount,
    int TotalOptionalCount);
