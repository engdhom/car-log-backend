using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Features.Client.Vehicles.Common.Dto;

namespace CarLog.Application.Features.Client.Vehicles.Common.VehicleReader;

/// <summary>
/// Builds the vehicle responses with the make and model names.
/// </summary>
internal interface IVehicleReader
{
    /// <summary>Loads the names of the given makes and models in two queries.</summary>
    Task<ReferenceNames> LoadNamesAsync(IEnumerable<Guid?> makeIds, IEnumerable<Guid?> modelIds, CancellationToken cancellationToken = default);

    /// <summary>Returns the details of an owned vehicle.</summary>
    Task<VehicleDetailsOutDto> ReadDetailsAsync(OwnedVehicle owned, bool transferCodeExpiredNotice, CancellationToken cancellationToken = default);
}
