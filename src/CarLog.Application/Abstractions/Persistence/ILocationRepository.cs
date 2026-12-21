using CarLog.Domain.Entities;

namespace CarLog.Application.Abstractions.Persistence;

/// <summary>
/// Read access to the country, region and city reference lists.
/// </summary>
public interface ILocationRepository : IRepository
{
    /// <summary>Returns all countries, Saudi Arabia first, then by Arabic name (D-12).</summary>
    Task<IReadOnlyList<Country>> GetCountriesAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns the ids of the countries that have regions.</summary>
    Task<IReadOnlySet<Guid>> GetCountryIdsWithRegionsAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns the regions of a country by Arabic name.</summary>
    Task<IReadOnlyList<Region>> GetRegionsAsync(Guid countryId, CancellationToken cancellationToken = default);

    /// <summary>Returns the cities of a region by Arabic name.</summary>
    Task<IReadOnlyList<City>> GetCitiesAsync(Guid regionId, CancellationToken cancellationToken = default);

    /// <summary>Finds a country, or null.</summary>
    Task<Country?> FindCountryAsync(Guid countryId, CancellationToken cancellationToken = default);

    /// <summary>Finds a region, or null.</summary>
    Task<Region?> FindRegionAsync(Guid regionId, CancellationToken cancellationToken = default);

    /// <summary>Finds a city, or null.</summary>
    Task<City?> FindCityAsync(Guid cityId, CancellationToken cancellationToken = default);

    /// <summary>Returns the calling codes of every country that has one, such as "+966".</summary>
    Task<IReadOnlyList<string>> GetCallingCodesAsync(CancellationToken cancellationToken = default);

    /// <summary>True when the country has at least one region.</summary>
    Task<bool> CountryHasRegionsAsync(Guid countryId, CancellationToken cancellationToken = default);
}
