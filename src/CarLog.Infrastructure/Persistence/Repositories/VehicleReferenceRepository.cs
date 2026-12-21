using CarLog.Application.Abstractions.Persistence;
using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IVehicleReferenceRepository"/>; every query is read-only.
/// </summary>
internal sealed class VehicleReferenceRepository(AppDbContext dbContext) : IVehicleReferenceRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<VehicleMake>> GetMakesAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Set<VehicleMake>().AsNoTracking().OrderBy(make => make.NameAr).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<VehicleModel>> GetModelsAsync(Guid makeId, CancellationToken cancellationToken = default) =>
        // Served by UX_VehicleModels_MakeId_NameAr
        await dbContext.Set<VehicleModel>().AsNoTracking()
            .Where(model => model.MakeId == makeId)
            .OrderBy(model => model.NameAr)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<VehicleMake>> GetMakesByIdsAsync(IReadOnlyCollection<Guid> makeIds, CancellationToken cancellationToken = default) =>
        await dbContext.Set<VehicleMake>().AsNoTracking().Where(make => makeIds.Contains(make.Id)).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<VehicleModel>> GetModelsByIdsAsync(IReadOnlyCollection<Guid> modelIds, CancellationToken cancellationToken = default) =>
        await dbContext.Set<VehicleModel>().AsNoTracking().Where(model => modelIds.Contains(model.Id)).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<bool> MakeExistsAsync(Guid makeId, CancellationToken cancellationToken = default) =>
        await dbContext.Set<VehicleMake>().AnyAsync(make => make.Id == makeId, cancellationToken);

    /// <inheritdoc />
    public async Task<VehicleModel?> FindModelAsync(Guid modelId, CancellationToken cancellationToken = default) =>
        await dbContext.Set<VehicleModel>().AsNoTracking().FirstOrDefaultAsync(model => model.Id == modelId, cancellationToken);
}
