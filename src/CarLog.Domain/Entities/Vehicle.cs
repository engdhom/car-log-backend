using CarLog.Domain.Common;
using CarLog.Domain.Enums;
using CarLog.Domain.ValueObjects;

namespace CarLog.Domain.Entities;

/// <summary>
/// One real vehicle with its Saudi plate. Its owner comes from <see cref="VehicleOwnership"/>;
/// a sale changes the owner, not the vehicle (database/entities/vehicles/Vehicle.md).
/// </summary>
public sealed class Vehicle : BaseEntity
{
    /// <summary>Used by EF Core.</summary>
    private Vehicle()
    {
    }

    /// <summary>Active, or Sold while waiting for the buyer (D-64).</summary>
    public VehicleStatus Status { get; private set; } = VehicleStatus.Active;

    /// <summary>When the owner marked it sold (UTC); set only while Sold.</summary>
    public DateTime? MarkedSoldAt { get; private set; }

    /// <summary>The keyed hash of the transfer code; the code itself is never stored (D-73, D-76).</summary>
    public string? TransferCodeHash { get; private set; }

    /// <summary>When the transfer code stops working (UTC), 30 days after it was made (D-74).</summary>
    public DateTime? TransferCodeExpiresAt { get; private set; }

    /// <summary>When an untaken sale expired, until the seller has seen the notice once (D-74).</summary>
    public DateTime? SaleExpiredNoticeAt { get; private set; }

    /// <summary>The make from the reference list, or null with <see cref="MakeOtherName"/>.</summary>
    public Guid? MakeId { get; private set; }

    /// <summary>The make written by the user when it is "Other".</summary>
    public string? MakeOtherName { get; private set; }

    /// <summary>The model from the reference list, or null with <see cref="ModelOtherName"/>.</summary>
    public Guid? ModelId { get; private set; }

    /// <summary>The model written by the user.</summary>
    public string? ModelOtherName { get; private set; }

    /// <summary>The model year (D-47).</summary>
    public short ModelYear { get; private set; }

    /// <summary>The plate letters in Arabic without spaces (D-48).</summary>
    public string PlateLetters { get; private set; } = string.Empty;

    /// <summary>The plate digits without leading zeros (D-69).</summary>
    public string PlateDigits { get; private set; } = string.Empty;

    /// <summary>The colour, or null (D-50).</summary>
    public VehicleColor? Color { get; private set; }

    /// <summary>The colour written by the user when it is Other.</summary>
    public string? ColorOtherName { get; private set; }

    /// <summary>The current owner's short name for the vehicle (D-51).</summary>
    public string? Nickname { get; private set; }

    /// <summary>The chassis number in upper case (D-53).</summary>
    public string? Vin { get; private set; }

    /// <summary>The odometer reading in km (D-54).</summary>
    public int? OdometerKm { get; private set; }

    /// <summary>The engine type (D-55).</summary>
    public EngineType? EngineType { get; private set; }

    /// <summary>The petrol grade (D-55).</summary>
    public FuelGrade? FuelGrade { get; private set; }

    /// <summary>Creates an active vehicle (FR-8).</summary>
    public static Vehicle Create(VehicleData data)
    {
        var vehicle = new Vehicle();
        vehicle.Update(data);

        return vehicle;
    }

    /// <summary>Replaces every editable detail (FR-11); the caller checks that it is Active.</summary>
    public void Update(VehicleData data)
    {
        MakeId = data.MakeId;
        MakeOtherName = data.MakeOtherName;
        ModelId = data.ModelId;
        ModelOtherName = data.ModelOtherName;
        ModelYear = data.ModelYear;
        PlateLetters = data.PlateLetters;
        PlateDigits = data.PlateDigits;
        Color = data.Color;
        ColorOtherName = data.ColorOtherName;
        Nickname = data.Nickname;
        Vin = data.Vin;
        OdometerKm = data.OdometerKm;
        EngineType = data.EngineType;
        FuelGrade = data.FuelGrade;
    }

    /// <summary>True when the vehicle is marked sold and its transfer code has expired (D-74).</summary>
    public bool IsSaleExpired(DateTime now) => Status == VehicleStatus.Sold && TransferCodeExpiresAt <= now;

    /// <summary>Marks it sold with a new transfer code (FR-14); the owner can no longer edit it.</summary>
    public void MarkSold(string transferCodeHash, DateTime transferCodeExpiresAt, DateTime now)
    {
        Status = VehicleStatus.Sold;
        MarkedSoldAt = now;
        TransferCodeHash = transferCodeHash;
        TransferCodeExpiresAt = transferCodeExpiresAt;
        SaleExpiredNoticeAt = null;
    }

    /// <summary>Replaces the transfer code; the old one stops working at once (FR-14 rule 7).</summary>
    public void ReplaceTransferCode(string transferCodeHash, DateTime transferCodeExpiresAt)
    {
        TransferCodeHash = transferCodeHash;
        TransferCodeExpiresAt = transferCodeExpiresAt;
    }

    /// <summary>Returns the vehicle to Active; the code stops working (D-66).</summary>
    public void CancelSale() => ClearSale();

    /// <summary>
    /// Returns an expired sale to Active and keeps the notice for the seller (D-74).
    /// Returns true when something changed.
    /// </summary>
    public bool ExpireSaleIfDue(DateTime now)
    {
        if (!IsSaleExpired(now))
        {
            return false;
        }

        var expiredAt = TransferCodeExpiresAt;
        ClearSale();
        SaleExpiredNoticeAt = expiredAt;

        return true;
    }

    /// <summary>Clears the one-time expiry notice after the seller has seen it.</summary>
    public void ClearSaleExpiredNotice() => SaleExpiredNoticeAt = null;

    /// <summary>Hands the vehicle to the buyer: Active again, with the buyer's nickname only (D-67).</summary>
    public void CompleteTransfer(string? buyerNickname)
    {
        ClearSale();
        Nickname = buyerNickname;
    }

    /// <summary>Clears the sale state and the transfer code.</summary>
    private void ClearSale()
    {
        Status = VehicleStatus.Active;
        MarkedSoldAt = null;
        TransferCodeHash = null;
        TransferCodeExpiresAt = null;
    }
}
