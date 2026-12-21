using CarLog.Application.Abstractions.Persistence;
using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="ILocationRepository"/>; every query is read-only.
/// </summary>
internal sealed class LocationRepository(AppDbContext dbContext) : ILocationRepository
{
    /// <summary>ISO code of the country listed first (D-12).</summary>
    private const string SaudiArabiaIsoCode = "SA";

    /// <inheritdoc />
    public async Task<IReadOnlyList<Country>> GetCountriesAsync(CancellationToken cancellationToken = default) =>
        // Saudi Arabia first, then Arabic alphabetical order
        await dbContext.Set<Country>().AsNoTracking()
            .OrderBy(country => country.IsoCode == SaudiArabiaIsoCode ? 0 : 1)
            .ThenBy(country => country.NameAr)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> GetCallingCodesAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Set<Country>().AsNoTracking()
            .Where(country => country.CallingCode != null)
            .Select(country => country.CallingCode!)
            .Distinct()
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlySet<Guid>> GetCountryIdsWithRegionsAsync(CancellationToken cancellationToken = default) =>
        // Distinct countries that appear in the regions table
        (await dbContext.Set<Region>().AsNoTracking()
            .Select(region => region.CountryId)
            .Distinct()
            .ToListAsync(cancellationToken)).ToHashSet();

    /// <inheritdoc />
    public async Task<IReadOnlyList<Region>> GetRegionsAsync(Guid countryId, CancellationToken cancellationToken = default) =>
        // Served by UX_Regions_CountryId_NameAr
        await dbContext.Set<Region>().AsNoTracking()
            .Where(region => region.CountryId == countryId)
            .OrderBy(region => region.NameAr)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<City>> GetCitiesAsync(Guid regionId, CancellationToken cancellationToken = default) =>
        // Served by UX_Cities_RegionId_NameAr
        await dbContext.Set<City>().AsNoTracking()
            .Where(city => city.RegionId == regionId)
            .OrderBy(city => city.NameAr)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<Country?> FindCountryAsync(Guid countryId, CancellationToken cancellationToken = default) =>
        dbContext.Set<Country>().AsNoTracking().SingleOrDefaultAsync(country => country.Id == countryId, cancellationToken);

    /// <inheritdoc />
    public Task<Region?> FindRegionAsync(Guid regionId, CancellationToken cancellationToken = default) =>
        dbContext.Set<Region>().AsNoTracking().SingleOrDefaultAsync(region => region.Id == regionId, cancellationToken);

    /// <inheritdoc />
    public Task<City?> FindCityAsync(Guid cityId, CancellationToken cancellationToken = default) =>
        dbContext.Set<City>().AsNoTracking().SingleOrDefaultAsync(city => city.Id == cityId, cancellationToken);

    /// <inheritdoc />
    public Task<bool> CountryHasRegionsAsync(Guid countryId, CancellationToken cancellationToken = default) =>
        dbContext.Set<Region>().AnyAsync(region => region.CountryId == countryId, cancellationToken);
}
