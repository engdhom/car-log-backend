namespace CarLog.Application.Features.Client.Vehicles.Common.VehicleFormPreparer;

/// <summary>
/// Turns the vehicle form into checked values: normalise, validate, then check the reference lists.
/// </summary>
internal interface IVehicleFormPreparer
{
    /// <summary>Returns the clean form, or throws ValidationException or InvalidReference.</summary>
    Task<VehicleForm> PrepareAsync(IVehicleInput input, string? transferCode, CancellationToken cancellationToken = default);
}
