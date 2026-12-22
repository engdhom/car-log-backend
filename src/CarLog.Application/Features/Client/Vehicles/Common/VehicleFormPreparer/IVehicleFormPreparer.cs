namespace CarLog.Application.Features.Client.Vehicles.Common.VehicleFormPreparer;

/// <summary>
/// Turns the vehicle form into checked values: normalise, validate, then check the reference lists.
/// </summary>
internal interface IVehicleFormPreparer
{
    /// <summary>Returns the clean form, or throws ValidationException or InvalidReference.</summary>
    Task<VehicleForm> PrepareAsync(IVehicleInput input, string? transferCode, CancellationToken cancellationToken = default);

    /// <summary>Returns the normalised form without validating it, so the plate can be checked first (D-78).</summary>
    VehicleForm Normalize(IVehicleInput input, string? transferCode);

    /// <summary>True when the plate letters and digits pass their rules; nothing is thrown.</summary>
    Task<bool> HasValidPlateAsync(VehicleForm form, CancellationToken cancellationToken = default);

    /// <summary>Validates only the transfer code step: the code and the optional nickname (D-78).</summary>
    Task ValidateTransferStepAsync(VehicleForm form, CancellationToken cancellationToken = default);
}
