using CarLog.Domain.Common;
using CarLog.Domain.Enums;

namespace CarLog.Domain.Entities;

/// <summary>
/// A period in which a user owns a vehicle. The open one (EndedAt null) is the current owner.
/// CreatedAt is the start of the ownership.
/// </summary>
public sealed class VehicleOwnership : BaseEntity
{
    /// <summary>Used by EF Core.</summary>
    private VehicleOwnership()
    {
    }

    /// <summary>The vehicle.</summary>
    public Guid VehicleId { get; private set; }

    /// <summary>The owner.</summary>
    public Guid OwnerUserId { get; private set; }

    /// <summary>When the ownership ended (UTC); null for the current owner.</summary>
    public DateTime? EndedAt { get; private set; }

    /// <summary>Why the ownership ended.</summary>
    public VehicleOwnershipEndReason? EndReason { get; private set; }

    /// <summary>Opens an ownership for the user.</summary>
    public static VehicleOwnership Start(Guid vehicleId, Guid ownerUserId) => new()
    {
        VehicleId = vehicleId,
        OwnerUserId = ownerUserId
    };

    /// <summary>Ends the ownership.</summary>
    public void End(VehicleOwnershipEndReason reason, DateTime now)
    {
        EndedAt = now;
        EndReason = reason;
    }
}
