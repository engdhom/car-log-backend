using CarLog.Domain.Entities;

namespace CarLog.Application.Abstractions.Persistence;

/// <summary>
/// Data access for the sellers' read-only copies.
/// </summary>
public interface ISoldVehicleCopyRepository : IRepository<SoldVehicleCopy>
{
    /// <summary>Returns the user's copies, newest sale first, read-only.</summary>
    Task<IReadOnlyList<SoldVehicleCopy>> GetAllOwnedAsync(Guid ownerUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns the copy when it belongs to the user, tracked, or null.</summary>
    Task<SoldVehicleCopy?> GetOwnedAsync(Guid copyId, Guid ownerUserId, CancellationToken cancellationToken = default);
}
