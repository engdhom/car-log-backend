using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Accounts.UpdateProfile.Dto;

/// <summary>
/// Input for saving the profile; every field replaces the stored value (FR-6).
/// </summary>
/// <param name="UserId">The signed-in user, from the access token.</param>
/// <param name="FullName">The full name.</param>
/// <param name="CountryId">The country, or null.</param>
/// <param name="RegionId">The region, or null.</param>
/// <param name="CityId">The city, or null.</param>
/// <param name="PhoneNumber">The mobile number, or null or empty for none.</param>
/// <param name="Gender">The gender, or null.</param>
public sealed record UpdateProfileInDto(
    Guid UserId,
    string FullName,
    Guid? CountryId,
    Guid? RegionId,
    Guid? CityId,
    string? PhoneNumber,
    Gender? Gender);
