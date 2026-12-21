using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Features.Client.Locations.GetCountries.Dto;

namespace CarLog.Application.Features.Client.Locations.GetCountries;

/// <summary>
/// Default implementation of <see cref="IGetCountriesUseCase"/>.
/// </summary>
internal sealed class GetCountriesUseCase(ILocationRepository locations) : IGetCountriesUseCase
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<GetCountriesOutDto>> ExecuteAsync(GetCountriesInDto input, CancellationToken cancellationToken = default)
    {
        // Countries in display order, and which of them have regions
        var countries = await locations.GetCountriesAsync(cancellationToken);
        var countryIdsWithRegions = await locations.GetCountryIdsWithRegionsAsync(cancellationToken);

        return countries
            .Select(country => new GetCountriesOutDto(
                country.Id,
                country.NameAr,
                country.NameEn,
                country.CallingCode,
                countryIdsWithRegions.Contains(country.Id)))
            .ToList();
    }
}
