using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Locations.GetRegions.Dto;

namespace CarLog.Application.Features.Client.Locations.GetRegions;

/// <summary>
/// Lists the regions of a country by Arabic name; an unknown country gives an empty list (FR-6).
/// </summary>
public interface IGetRegionsUseCase : IUseCase<GetRegionsInDto, IReadOnlyList<GetRegionsOutDto>>;
