using CarLog.Application.Common.Enums;
using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Vehicles.GetVehicles.Dto;

/// <summary>
/// One card in "My vehicles" (FR-9).
/// </summary>
/// <param name="Kind">Vehicle (open with the vehicle route) or SoldCopy (open with the copy route).</param>
/// <param name="Id">The vehicle or copy id.</param>
/// <param name="Nickname">The short name, or null.</param>
/// <param name="Make">The make from the list, or null.</param>
/// <param name="MakeOtherName">The written make.</param>
/// <param name="Model">The model from the list, or null.</param>
/// <param name="ModelOtherName">The written model.</param>
/// <param name="ModelYear">The model year.</param>
/// <param name="Plate">The plate.</param>
/// <param name="Color">The colour, or null.</param>
/// <param name="ColorOtherName">The written colour with Other.</param>
/// <param name="Status">Active or Sold; always Sold for a copy.</param>
/// <param name="MarkedSoldAt">When it was marked sold, or null while Active.</param>
public sealed record VehicleCardOutDto(
    VehicleCardKind Kind,
    Guid Id,
    string? Nickname,
    ReferenceItemDto? Make,
    string? MakeOtherName,
    ReferenceItemDto? Model,
    string? ModelOtherName,
    int ModelYear,
    PlateDto Plate,
    VehicleColor? Color,
    string? ColorOtherName,
    VehicleStatus Status,
    DateTime? MarkedSoldAt);
