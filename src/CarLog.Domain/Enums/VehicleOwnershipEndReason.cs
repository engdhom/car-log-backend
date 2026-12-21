namespace CarLog.Domain.Enums;

/// <summary>
/// Why an ownership ended.
/// </summary>
public enum VehicleOwnershipEndReason
{
    /// <summary>A new owner took the vehicle with the transfer code.</summary>
    Sold,

    /// <summary>The owner deleted the vehicle (D-56).</summary>
    Deleted
}
