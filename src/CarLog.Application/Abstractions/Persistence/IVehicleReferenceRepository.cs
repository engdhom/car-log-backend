using CarLog.Domain.Entities;

namespace CarLog.Application.Abstractions.Persistence;

/// <summary>
/// Read access to the vehicle makes and models reference lists (D-46).
/// </summary>
public interface IVehicleReferenceRepository : IRepository
{
    /// <summary>Returns all makes by Arabic name.</summary>
    Task<IReadOnlyList<VehicleMake>> GetMakesAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns the models of a make by Arabic name.</summary>
    Task<IReadOnlyList<VehicleModel>> GetModelsAsync(Guid makeId, CancellationToken cancellationToken = default);

    /// <summary>Returns the makes with the given ids.</summary>
    Task<IReadOnlyList<VehicleMake>> GetMakesByIdsAsync(IReadOnlyCollection<Guid> makeIds, CancellationToken cancellationToken = default);

    /// <summary>Returns the models with the given ids.</summary>
    Task<IReadOnlyList<VehicleModel>> GetModelsByIdsAsync(IReadOnlyCollection<Guid> modelIds, CancellationToken cancellationToken = default);

    /// <summary>True when the make exists.</summary>
    Task<bool> MakeExistsAsync(Guid makeId, CancellationToken cancellationToken = default);

    /// <summary>Finds a model, or null.</summary>
    Task<VehicleModel?> FindModelAsync(Guid modelId, CancellationToken cancellationToken = default);
}
