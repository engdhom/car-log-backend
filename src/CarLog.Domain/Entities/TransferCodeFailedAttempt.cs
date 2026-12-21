using CarLog.Domain.Common;

namespace CarLog.Domain.Entities;

/// <summary>
/// A wrong transfer code entered by a user for a vehicle, used for the 15-minute lock (D-73).
/// CreatedAt is the time of the attempt; nothing of the entered code is stored.
/// </summary>
public sealed class TransferCodeFailedAttempt : BaseEntity
{
    /// <summary>Used by EF Core.</summary>
    private TransferCodeFailedAttempt()
    {
    }

    /// <summary>The user who entered the wrong code.</summary>
    public Guid UserId { get; private set; }

    /// <summary>The vehicle they tried to take.</summary>
    public Guid VehicleId { get; private set; }

    /// <summary>Records a wrong attempt.</summary>
    public static TransferCodeFailedAttempt Record(Guid userId, Guid vehicleId) => new()
    {
        UserId = userId,
        VehicleId = vehicleId
    };
}
