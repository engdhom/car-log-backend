using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Errors;
using FluentValidation;

namespace CarLog.Application.Features.Client.Vehicles.Common.VehicleFormPreparer;

/// <summary>
/// Default implementation of <see cref="IVehicleFormPreparer"/>.
/// </summary>
internal sealed class VehicleFormPreparer(IVehicleReferenceRepository references, IValidator<VehicleForm> validator)
    : IVehicleFormPreparer
{
    /// <inheritdoc />
    public async Task<VehicleForm> PrepareAsync(IVehicleInput input, string? transferCode, CancellationToken cancellationToken = default)
    {
        // Clean, then the field rules
        var form = VehicleFormNormalizer.Normalize(input, transferCode);
        await validator.ValidateAndThrowAsync(form, cancellationToken);

        // The make must be in the list
        if (form.MakeId is { } makeId && !await references.MakeExistsAsync(makeId, cancellationToken))
        {
            throw InvalidReference("makeId");
        }

        // The model must be a model of that make; an "Other" make has a written model only (D-46)
        if (form.ModelId is { } modelId)
        {
            var model = await references.FindModelAsync(modelId, cancellationToken);
            if (model is null || form.MakeId is null || model.MakeId != form.MakeId)
            {
                throw InvalidReference("modelId");
            }
        }

        return form;
    }

    /// <inheritdoc />
    public VehicleForm Normalize(IVehicleInput input, string? transferCode) => VehicleFormNormalizer.Normalize(input, transferCode);

    /// <inheritdoc />
    public async Task<bool> HasValidPlateAsync(VehicleForm form, CancellationToken cancellationToken = default) =>
        (await validator.ValidateAsync(
            form,
            // The plate rules carry their JSON names, which IncludeProperties matches on
            options => options.IncludeProperties(VehicleFormValidator.PlateLettersField, VehicleFormValidator.PlateDigitsField),
            cancellationToken)).IsValid;

    /// <inheritdoc />
    public async Task ValidateTransferStepAsync(VehicleForm form, CancellationToken cancellationToken = default) =>
        await validator.ValidateAsync(
            form,
            options => options.IncludeProperties(nameof(VehicleForm.TransferCode), nameof(VehicleForm.Nickname)).ThrowOnFailures(),
            cancellationToken);

    /// <summary>The InvalidReference error for a field.</summary>
    private static AppException InvalidReference(string field) =>
        new(VehicleErrorCodes.InvalidReference, ErrorKind.InvalidRequest, new Dictionary<string, object> { ["field"] = field });
}
