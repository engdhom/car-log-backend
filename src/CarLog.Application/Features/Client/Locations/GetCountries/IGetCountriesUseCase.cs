using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Locations.GetCountries.Dto;

namespace CarLog.Application.Features.Client.Locations.GetCountries;

/// <summary>
/// Lists all countries, Saudi Arabia first then by Arabic name (FR-6, D-12).
/// </summary>
public interface IGetCountriesUseCase : IUseCase<GetCountriesInDto, IReadOnlyList<GetCountriesOutDto>>;
