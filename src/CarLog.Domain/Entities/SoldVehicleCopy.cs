using CarLog.Domain.Common;
using CarLog.Domain.Enums;

namespace CarLog.Domain.Entities;

/// <summary>
/// The seller's read-only copy of a vehicle as it was on the day it was marked sold (D-65).
/// Created when the buyer takes the vehicle; never changed afterwards.
/// </summary>
public sealed class SoldVehicleCopy : BaseEntity
{
    /// <summary>Used by EF Core.</summary>
    private SoldVehicleCopy()
    {
    }

    /// <summary>The seller's ownership that ended with the sale.</summary>
    public Guid VehicleOwnershipId { get; private set; }

    /// <summary>The seller who owns this copy.</summary>
    public Guid OwnerUserId { get; private set; }

    /// <summary>When the seller marked the vehicle sold (UTC).</summary>
    public DateTime MarkedSoldAt { get; private set; }

    /// <summary>The make from the reference list, or null.</summary>
    public Guid? MakeId { get; private set; }

    /// <summary>The make written by the seller.</summary>
    public string? MakeOtherName { get; private set; }

    /// <summary>The model from the reference list, or null.</summary>
    public Guid? ModelId { get; private set; }

    /// <summary>The model written by the seller.</summary>
    public string? ModelOtherName { get; private set; }

    /// <summary>The model year.</summary>
    public short ModelYear { get; private set; }

    /// <summary>The plate letters in Arabic.</summary>
    public string PlateLetters { get; private set; } = string.Empty;

    /// <summary>The plate digits.</summary>
    public string PlateDigits { get; private set; } = string.Empty;

    /// <summary>The colour, or null.</summary>
    public VehicleColor? Color { get; private set; }

    /// <summary>The colour written by the seller.</summary>
    public string? ColorOtherName { get; private set; }

    /// <summary>The seller's own short name; it never moves to the buyer (D-67).</summary>
    public string? Nickname { get; private set; }

    /// <summary>The chassis number.</summary>
    public string? Vin { get; private set; }

    /// <summary>The odometer reading on the sale day.</summary>
    public int? OdometerKm { get; private set; }

    /// <summary>The engine type.</summary>
    public EngineType? EngineType { get; private set; }

    /// <summary>The petrol grade.</summary>
    public FuelGrade? FuelGrade { get; private set; }

    /// <summary>Copies the sold vehicle for the seller whose ownership ends now.</summary>
    public static SoldVehicleCopy Take(Vehicle vehicle, VehicleOwnership sellerOwnership) => new()
    {
        VehicleOwnershipId = sellerOwnership.Id,
        OwnerUserId = sellerOwnership.OwnerUserId,
        MarkedSoldAt = vehicle.MarkedSoldAt ?? throw new InvalidOperationException("The vehicle is not marked sold."),
        MakeId = vehicle.MakeId,
        MakeOtherName = vehicle.MakeOtherName,
        ModelId = vehicle.ModelId,
        ModelOtherName = vehicle.ModelOtherName,
        ModelYear = vehicle.ModelYear,
        PlateLetters = vehicle.PlateLetters,
        PlateDigits = vehicle.PlateDigits,
        Color = vehicle.Color,
        ColorOtherName = vehicle.ColorOtherName,
        Nickname = vehicle.Nickname,
        Vin = vehicle.Vin,
        OdometerKm = vehicle.OdometerKm,
        EngineType = vehicle.EngineType,
        FuelGrade = vehicle.FuelGrade
    };
}
