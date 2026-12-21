namespace CarLog.Domain.Enums;

/// <summary>
/// Whether the owner can edit the vehicle (D-64).
/// </summary>
public enum VehicleStatus
{
    /// <summary>Normal; the current owner can edit it.</summary>
    Active,

    /// <summary>Marked sold and waiting for the buyer's transfer code; read only.</summary>
    Sold
}
