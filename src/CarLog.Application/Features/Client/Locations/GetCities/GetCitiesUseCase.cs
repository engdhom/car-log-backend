using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Features.Client.Locations.GetCities.Dto;

namespace CarLog.Application.Features.Client.Locations.GetCities;

/// <summary>
/// Default implementation of <see cref="IGetCitiesUseCase"/>.
/// </summary>
internal sealed class GetCitiesUseCase(ILocationRepository locations) : IGetCitiesUseCase
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<GetCitiesOutDto>> ExecuteAsync(GetCitiesInDto input, CancellationToken cancellationToken = default)
    {
        // Read and map in the stored order
        var items = await locations.GetCitiesAsync(input.RegionId, cancellationToken);

        return items.Select(item => new GetCitiesOutDto(item.Id, item.NameAr, item.NameEn)).ToList();
    }
}
