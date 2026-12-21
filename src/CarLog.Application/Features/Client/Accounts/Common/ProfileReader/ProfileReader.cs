using CarLog.Application.Abstractions.Persistence;
using CarLog.Domain.Entities;

namespace CarLog.Application.Features.Client.Accounts.Common.ProfileReader;

/// <summary>
/// Default implementation of <see cref="IProfileReader"/>.
/// </summary>
internal sealed class ProfileReader(ILocationRepository locations) : IProfileReader
{
    /// <summary>Optional fields when the country has regions: country, region, city, mobile, gender.</summary>
    private const int OptionalFieldsWithRegions = 5;

    /// <summary>Optional fields when the country has no regions: country, mobile, gender.</summary>
    private const int OptionalFieldsWithoutRegions = 3;

    /// <inheritdoc />
    public async Task<ProfileOutDto> ReadAsync(User user, CancellationToken cancellationToken = default)
    {
        // Location names for the chosen ids
        var country = user.CountryId is { } countryId ? await locations.FindCountryAsync(countryId, cancellationToken) : null;
        var region = user.RegionId is { } regionId ? await locations.FindRegionAsync(regionId, cancellationToken) : null;
        var city = user.CityId is { } cityId ? await locations.FindCityAsync(cityId, cancellationToken) : null;

        // Region and city do not count when the chosen country has no regions (D-36)
        var countryHasRegions = country is null || await locations.CountryHasRegionsAsync(country.Id, cancellationToken);
        var totalOptionalCount = countryHasRegions ? OptionalFieldsWithRegions : OptionalFieldsWithoutRegions;
        var completedOptionalCount = new object?[] { country, region, city, user.PhoneNumber, user.Gender }
            .Count(value => value is not null);

        return new ProfileOutDto(
            user.FullName,
            user.Email,
            country is null ? null : new LocationOutDto(country.Id, country.NameAr, country.NameEn),
            region is null ? null : new LocationOutDto(region.Id, region.NameAr, region.NameEn),
            city is null ? null : new LocationOutDto(city.Id, city.NameAr, city.NameEn),
            user.PhoneNumber,
            user.Gender,
            completedOptionalCount,
            totalOptionalCount);
    }
}
