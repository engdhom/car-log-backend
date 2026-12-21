using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Locations.GetCities.Dto;

namespace CarLog.Application.Features.Client.Locations.GetCities;

/// <summary>
/// Lists the cities of a region by Arabic name; an unknown region gives an empty list (FR-6).
/// </summary>
public interface IGetCitiesUseCase : IUseCase<GetCitiesInDto, IReadOnlyList<GetCitiesOutDto>>;
