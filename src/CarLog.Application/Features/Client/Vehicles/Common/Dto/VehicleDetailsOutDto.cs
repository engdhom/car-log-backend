using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Vehicles.Common.Dto;

/// <summary>
/// A vehicle the user owns, with every detail (FR-10).
/// </summary>
/// <param name="Id">The vehicle id.</param>
/// <param name="Nickname">The user's short name, or null.</param>
/// <param name="Make">The make from the list, or null.</param>
/// <param name="MakeOtherName">The written make when <paramref name="Make"/> is null.</param>
/// <param name="Model">The model from the list, or null.</param>
/// <param name="ModelOtherName">The written model when <paramref name="Model"/> is null.</param>
/// <param name="ModelYear">The model year.</param>
/// <param name="Plate">The plate.</param>
/// <param name="Color">The colour, or null.</param>
/// <param name="ColorOtherName">The written colour with Other.</param>
/// <param name="Status">Active or Sold.</param>
/// <param name="MarkedSoldAt">When it was marked sold, only while Sold.</param>
/// <param name="Vin">The chassis number, or null.</param>
/// <param name="OdometerKm">The odometer reading, or null.</param>
/// <param name="EngineType">The engine type, or null.</param>
/// <param name="FuelGrade">The petrol grade, or null.</param>
/// <param name="AddedAt">The start of this user's ownership.</param>
/// <param name="TransferCodeExpiresAt">When the transfer code expires, only while Sold (D-76).</param>
/// <param name="TransferCodeExpiredNotice">True once, after an untaken sale expired (D-74).</param>
public sealed record VehicleDetailsOutDto(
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
    DateTime? MarkedSoldAt,
    string? Vin,
    int? OdometerKm,
    EngineType? EngineType,
    FuelGrade? FuelGrade,
    DateTime AddedAt,
    DateTime? TransferCodeExpiresAt,
    bool TransferCodeExpiredNotice);
