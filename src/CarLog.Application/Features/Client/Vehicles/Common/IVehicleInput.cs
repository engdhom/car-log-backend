using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Vehicles.Common;

/// <summary>
/// The vehicle form fields shared by adding and editing a vehicle (FR-8, FR-11).
/// </summary>
public interface IVehicleInput
{
    /// <summary>The make from the list, or null with <see cref="MakeOtherName"/>.</summary>
    Guid? MakeId { get; }

    /// <summary>The make written by the user ("Other").</summary>
    string? MakeOtherName { get; }

    /// <summary>The model from the list, or null with <see cref="ModelOtherName"/>.</summary>
    Guid? ModelId { get; }

    /// <summary>The model written by the user.</summary>
    string? ModelOtherName { get; }

    /// <summary>The model year.</summary>
    int ModelYear { get; }

    /// <summary>The Saudi plate.</summary>
    PlateDto? Plate { get; }

    /// <summary>The colour, or null.</summary>
    VehicleColor? Color { get; }

    /// <summary>The written colour, used only with Other.</summary>
    string? ColorOtherName { get; }

    /// <summary>The short name, or null or empty for none.</summary>
    string? Nickname { get; }

    /// <summary>The chassis number, or null or empty for none.</summary>
    string? Vin { get; }

    /// <summary>The odometer reading in km, or null.</summary>
    int? OdometerKm { get; }

    /// <summary>The engine type, or null.</summary>
    EngineType? EngineType { get; }

    /// <summary>The petrol grade, or null.</summary>
    FuelGrade? FuelGrade { get; }
}
