using CarLog.Domain.Enums;
using FluentValidation;

namespace CarLog.Application.Features.Client.Vehicles.Common.VehicleFormPreparer;

/// <summary>
/// Field rules of the vehicle form (FR-8); expects normalised input. Each field returns its first failing rule.
/// The reference lists need the database, so the preparer checks them.
/// </summary>
internal sealed class VehicleFormValidator : AbstractValidator<VehicleForm>
{
    /// <summary>The JSON field name of the plate letters, used in the error list and to validate the plate alone.</summary>
    public const string PlateLettersField = "plate.letters";

    /// <summary>The JSON field name of the plate digits.</summary>
    public const string PlateDigitsField = "plate.digits";

    /// <summary>The 1 to 3 Saudi plate letters (FR-8).</summary>
    private const string PlateLettersPattern = "^[ابحدرسصطعقكلمنهوى]{1,3}$";

    /// <summary>Creates the rules.</summary>
    public VehicleFormValidator(TimeProvider timeProvider)
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        // Make and model: from the list or written, exactly one each (D-46)
        RuleFor(form => form.MakeId)
            .Must((form, makeId) => makeId is null != form.MakeOtherName is null).WithErrorCode(VehicleRuleCodes.MakeRequired);
        RuleFor(form => form.MakeOtherName)
            .Length(2, 50).WithErrorCode(VehicleRuleCodes.MakeOtherNameLength);
        RuleFor(form => form.ModelId)
            .Must((form, modelId) => modelId is null != form.ModelOtherName is null).WithErrorCode(VehicleRuleCodes.ModelRequired);
        RuleFor(form => form.ModelOtherName)
            .Length(1, 50).WithErrorCode(VehicleRuleCodes.ModelOtherNameLength);

        // From 1950 to next calendar year (D-47)
        RuleFor(form => form.ModelYear)
            .Must(modelYear => modelYear >= VehicleRules.MinModelYear && modelYear <= timeProvider.GetUtcNow().Year + 1)
            .WithErrorCode(VehicleRuleCodes.ModelYearRange);

        // Saudi plate (D-48, D-69)
        RuleFor(form => form.PlateLetters)
            .NotEmpty().WithErrorCode(VehicleRuleCodes.PlateLettersRequired)
            .Matches(PlateLettersPattern).WithErrorCode(VehicleRuleCodes.PlateLettersInvalid)
            .OverridePropertyName(PlateLettersField);
        RuleFor(form => form.PlateDigits)
            .NotEmpty().WithErrorCode(VehicleRuleCodes.PlateDigitsRequired)
            .Matches("^[0-9]{1,4}$").WithErrorCode(VehicleRuleCodes.PlateDigitsInvalid)
            .NotEqual("0").WithErrorCode(VehicleRuleCodes.PlateDigitsAllZeros)
            .OverridePropertyName(PlateDigitsField);

        // The written colour is needed with Other (D-50)
        RuleFor(form => form.ColorOtherName)
            .NotNull().WithErrorCode(VehicleRuleCodes.ColorOtherNameLength)
            .Length(2, 30).WithErrorCode(VehicleRuleCodes.ColorOtherNameLength)
            .When(form => form.Color == VehicleColor.Other);

        // Nickname, chassis number and odometer (D-51, D-53, D-54)
        RuleFor(form => form.Nickname)
            .MaximumLength(30).WithErrorCode(VehicleRuleCodes.NicknameLength);
        RuleFor(form => form.Vin)
            .Length(17).WithErrorCode(VehicleRuleCodes.VinLength)
            .Matches("^[A-HJ-NPR-Z0-9]+$").WithErrorCode(VehicleRuleCodes.VinForbiddenLetters);
        RuleFor(form => form.OdometerKm)
            .InclusiveBetween(0, VehicleRules.MaxOdometerKm).WithErrorCode(VehicleRuleCodes.OdometerRange);

        // A fuel grade only for petrol or hybrid (D-55)
        RuleFor(form => form.FuelGrade)
            .Null().WithErrorCode(VehicleRuleCodes.FuelGradeNotAllowed)
            .When(form => form.EngineType is not (EngineType.Petrol or EngineType.Hybrid));

        // The transfer code is 8 digits (FR-14)
        RuleFor(form => form.TransferCode)
            .Matches("^[0-9]{8}$").WithErrorCode(VehicleRuleCodes.TransferCodeFormat);
    }
}
