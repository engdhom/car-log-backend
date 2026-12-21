using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Features.Client.Locations.GetRegions.Dto;

namespace CarLog.Application.Features.Client.Locations.GetRegions;

/// <summary>
/// Default implementation of <see cref="IGetRegionsUseCase"/>.
/// </summary>
internal sealed class GetRegionsUseCase(ILocationRepository locations) : IGetRegionsUseCase
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<GetRegionsOutDto>> ExecuteAsync(GetRegionsInDto input, CancellationToken cancellationToken = default)
    {
        // Read and map in the stored order
        var items = await locations.GetRegionsAsync(input.CountryId, cancellationToken);

        return items.Select(item => new GetRegionsOutDto(item.Id, item.NameAr, item.NameEn)).ToList();
    }
}
