using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Vehicles.AddVehicle.Dto;
using CarLog.Application.Features.Client.Vehicles.Common;
using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Application.Features.Client.Vehicles.Common.VehicleFormPreparer;
using CarLog.Application.Tests.Support;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using FluentValidation;
using NSubstitute;

namespace CarLog.Application.Tests.Features.Client.Vehicles;

/// <summary>Cleaning and checking the vehicle form: plate (D-48, D-69), fields (D-46 to D-55) and the lists (InvalidReference).</summary>
public sealed class VehicleFormPreparerTests
{
    private static readonly Guid ToyotaId = Guid.NewGuid();
    private static readonly Guid CamryId = Guid.NewGuid();
    private static readonly Guid OtherMakeModelId = Guid.NewGuid();

    private readonly IVehicleReferenceRepository references = Substitute.For<IVehicleReferenceRepository>();

    public VehicleFormPreparerTests()
    {
        references.MakeExistsAsync(ToyotaId, Arg.Any<CancellationToken>()).Returns(true);
        references.FindModelAsync(CamryId, Arg.Any<CancellationToken>())
            .Returns(EntityFactory.Create<VehicleModel>().With(nameof(VehicleModel.MakeId), ToyotaId));
        references.FindModelAsync(OtherMakeModelId, Arg.Any<CancellationToken>())
            .Returns(EntityFactory.Create<VehicleModel>().With(nameof(VehicleModel.MakeId), Guid.NewGuid()));
    }

    private VehicleFormPreparer Preparer() =>
        new(references, new VehicleFormValidator(new FixedTimeProvider(TestData.Now)));

    internal static AddVehicleInDto Input(
        string letters = "ا ب ح",
        string digits = "1234",
        Guid? makeId = null,
        string? makeOtherName = null,
        Guid? modelId = null,
        string? modelOtherName = null,
        int modelYear = 2024,
        VehicleColor? color = null,
        string? colorOtherName = null,
        string? nickname = null,
        string? vin = null,
        int? odometerKm = null,
        EngineType? engineType = null,
        FuelGrade? fuelGrade = null,
        string? transferCode = null,
        bool useListMake = true) => new(
        Guid.NewGuid(),
        useListMake && makeOtherName is null ? makeId ?? ToyotaId : makeId,
        makeOtherName,
        useListMake && makeOtherName is null && modelOtherName is null ? modelId ?? CamryId : modelId,
        modelOtherName,
        modelYear,
        new PlateDto(letters, digits),
        color,
        colorOtherName,
        nickname,
        vin,
        odometerKm,
        engineType,
        fuelGrade,
        transferCode);

    private async Task<VehicleForm> Prepare(AddVehicleInDto input) => await Preparer().PrepareAsync(input, input.TransferCode);

    private async Task<string> FailsWith(AddVehicleInDto input, string propertyName)
    {
        var error = await Assert.ThrowsAsync<ValidationException>(() => Prepare(input));
        var failure = Assert.Single(error.Errors, failure => failure.PropertyName == propertyName);
        return failure.ErrorCode;
    }

    // ---------- Plate letters (D-48) ----------

    [Theory]
    [InlineData("ا ب ح", "ابح")]
    [InlineData("أ إ آ", "ااا")]
    [InlineData("ي", "ى")]
    [InlineData("هـ", "ه")]
    [InlineData("ـبـ", "ب")]
    [InlineData("abj", "ابح")]
    [InlineData("A B J", "ابح")]
    [InlineData("dRs", "درس")]
    [InlineData("XTE", "صطع")]
    [InlineData("GKL", "قكل")]
    [InlineData("ZNH", "منه")]
    [InlineData("UV", "وى")]
    [InlineData("\u06CC", "ى")]
    [InlineData("\u06A9", "ك")]
    [InlineData("\u06BE", "ه")]
    [InlineData("\u06C1", "ه")]
    [InlineData("\u06A9 \u06CC \u06BE", "كىه")]
    public async Task Plate_letters_are_cleaned_to_their_Arabic_form(string letters, string expected)
    {
        var form = await Prepare(Input(letters: letters));

        Assert.Equal(expected, form.PlateLetters);
    }

    [Theory]
    [InlineData("\u06A9\u06C1\u06CC", "كهى")]
    [InlineData("\u06A9\u06BE\u06CC", "كهى")]
    [InlineData("\u06CC\u06A9", "ىك")]
    public async Task The_Persian_form_and_the_Arabic_form_give_the_same_plate_for_the_uniqueness_check(string persian, string arabic)
    {
        var persianForm = await Prepare(Input(letters: persian));
        var arabicForm = await Prepare(Input(letters: arabic));

        Assert.Equal(arabicForm.PlateLetters, persianForm.PlateLetters);
        Assert.Equal(arabic, persianForm.PlateLetters);
    }

    [Theory]
    [InlineData("", VehicleRuleCodes.PlateLettersRequired)]
    [InlineData("   ", VehicleRuleCodes.PlateLettersRequired)]
    [InlineData("ابحد", VehicleRuleCodes.PlateLettersInvalid)]
    [InlineData("ث", VehicleRuleCodes.PlateLettersInvalid)]
    [InlineData("ج", VehicleRuleCodes.PlateLettersInvalid)]
    [InlineData("F", VehicleRuleCodes.PlateLettersInvalid)]
    [InlineData("ا1", VehicleRuleCodes.PlateLettersInvalid)]
    public async Task Wrong_plate_letters_fail(string letters, string code)
    {
        Assert.Equal(code, await FailsWith(Input(letters: letters), "plate.letters"));
    }

    // ---------- Plate digits (D-69) ----------

    [Theory]
    [InlineData("0123", "123")]
    [InlineData("0001", "1")]
    [InlineData("١٢٣٤", "1234")]
    [InlineData("۱۲۳", "123")]
    [InlineData(" 12 34 ", "1234")]
    [InlineData("1000", "1000")]
    public async Task Plate_digits_are_cleaned(string digits, string expected)
    {
        var form = await Prepare(Input(digits: digits));

        Assert.Equal(expected, form.PlateDigits);
    }

    [Theory]
    [InlineData("", VehicleRuleCodes.PlateDigitsRequired)]
    [InlineData("12345", VehicleRuleCodes.PlateDigitsInvalid)]
    [InlineData("12a", VehicleRuleCodes.PlateDigitsInvalid)]
    [InlineData("-12", VehicleRuleCodes.PlateDigitsInvalid)]
    [InlineData("0", VehicleRuleCodes.PlateDigitsAllZeros)]
    [InlineData("0000", VehicleRuleCodes.PlateDigitsAllZeros)]
    [InlineData("٠٠", VehicleRuleCodes.PlateDigitsAllZeros)]
    public async Task Wrong_plate_digits_fail(string digits, string code)
    {
        Assert.Equal(code, await FailsWith(Input(digits: digits), "plate.digits"));
    }

    [Fact]
    public async Task A_missing_plate_fails_on_both_parts()
    {
        var input = Input() with { Plate = null };

        var error = await Assert.ThrowsAsync<ValidationException>(() => Prepare(input));

        Assert.Contains(error.Errors, failure => failure.PropertyName == "plate.letters" && failure.ErrorCode == VehicleRuleCodes.PlateLettersRequired);
        Assert.Contains(error.Errors, failure => failure.PropertyName == "plate.digits" && failure.ErrorCode == VehicleRuleCodes.PlateDigitsRequired);
    }

    // ---------- Make, model, year (D-46, D-47) ----------

    [Fact]
    public async Task Make_and_model_from_the_lists_pass()
    {
        var form = await Prepare(Input());

        Assert.Equal(ToyotaId, form.MakeId);
        Assert.Equal(CamryId, form.ModelId);
    }

    [Fact]
    public async Task Written_make_and_model_are_trimmed_and_spaces_joined()
    {
        var form = await Prepare(Input(makeOtherName: "  شيري   موتورز ", modelOtherName: " تيجو ", useListMake: false));

        Assert.Equal("شيري موتورز", form.MakeOtherName);
        Assert.Equal("تيجو", form.ModelOtherName);
    }

    [Fact]
    public async Task No_make_at_all_fails_with_MakeRequired()
    {
        Assert.Equal(VehicleRuleCodes.MakeRequired, await FailsWith(Input(useListMake: false, modelOtherName: "x"), "MakeId"));
    }

    [Fact]
    public async Task Both_a_listed_and_a_written_make_fail_with_MakeRequired()
    {
        var input = Input() with { MakeOtherName = "شيري" };

        Assert.Equal(VehicleRuleCodes.MakeRequired, await FailsWith(input, "MakeId"));
    }

    [Fact]
    public async Task A_blank_written_make_counts_as_missing()
    {
        Assert.Equal(VehicleRuleCodes.MakeRequired, await FailsWith(Input(makeOtherName: "   ", modelOtherName: "x", useListMake: false), "MakeId"));
    }

    [Theory]
    [InlineData("ش")]
    [InlineData("123456789012345678901234567890123456789012345678901")]
    public async Task A_written_make_outside_2_to_50_fails(string makeOtherName)
    {
        Assert.Equal(VehicleRuleCodes.MakeOtherNameLength, await FailsWith(Input(makeOtherName: makeOtherName, modelOtherName: "x", useListMake: false), "MakeOtherName"));
    }

    [Fact]
    public async Task No_model_fails_with_ModelRequired()
    {
        var input = Input() with { ModelId = null };

        Assert.Equal(VehicleRuleCodes.ModelRequired, await FailsWith(input, "ModelId"));
    }

    [Theory]
    [InlineData(1950)]
    [InlineData(2027)]
    public async Task Model_years_from_1950_to_next_year_pass(int modelYear)
    {
        var form = await Prepare(Input(modelYear: modelYear));

        Assert.Equal(modelYear, form.ModelYear);
    }

    [Theory]
    [InlineData(1949)]
    [InlineData(2028)]
    [InlineData(0)]
    public async Task Model_years_outside_the_range_fail(int modelYear)
    {
        Assert.Equal(VehicleRuleCodes.ModelYearRange, await FailsWith(Input(modelYear: modelYear), "ModelYear"));
    }

    // ---------- Colour, nickname, VIN, odometer, fuel (D-50 to D-55) ----------

    [Fact]
    public async Task The_written_colour_is_kept_only_with_Other()
    {
        Assert.Equal("عنابي", (await Prepare(Input(color: VehicleColor.Other, colorOtherName: " عنابي "))).ColorOtherName);
        Assert.Null((await Prepare(Input(color: VehicleColor.Red, colorOtherName: "عنابي"))).ColorOtherName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    [InlineData("ع")]
    public async Task Other_colour_without_a_2_character_name_fails(string? colorOtherName)
    {
        Assert.Equal(VehicleRuleCodes.ColorOtherNameLength, await FailsWith(Input(color: VehicleColor.Other, colorOtherName: colorOtherName), "ColorOtherName"));
    }

    [Fact]
    public async Task A_blank_nickname_becomes_null()
    {
        Assert.Null((await Prepare(Input(nickname: "   "))).Nickname);
    }

    [Fact]
    public async Task A_nickname_over_30_characters_fails()
    {
        Assert.Equal(VehicleRuleCodes.NicknameLength, await FailsWith(Input(nickname: new string('ع', 31)), "Nickname"));
    }

    [Theory]
    [InlineData(" 1hgcm82633a004352 ", "1HGCM82633A004352")]
    [InlineData("1HGCM82633A00435٢", "1HGCM82633A004352")]
    [InlineData("", null)]
    [InlineData("   ", null)]
    public async Task The_VIN_is_trimmed_upper_cased_and_digits_converted(string vin, string? expected)
    {
        Assert.Equal(expected, (await Prepare(Input(vin: vin))).Vin);
    }

    [Theory]
    [InlineData("1HGCM82633A00435", VehicleRuleCodes.VinLength)]
    [InlineData("1HGCM82633Q00435", VehicleRuleCodes.VinLength)]
    [InlineData("1HGCM82633A0043521", VehicleRuleCodes.VinLength)]
    [InlineData("1HGCM82633Q004352", VehicleRuleCodes.VinForbiddenLetters)]
    [InlineData("1HGCM82633I004352", VehicleRuleCodes.VinForbiddenLetters)]
    [InlineData("1HGCM82633O004352", VehicleRuleCodes.VinForbiddenLetters)]
    [InlineData("1HGCM82633A0043-2", VehicleRuleCodes.VinForbiddenLetters)]
    public async Task Wrong_VINs_fail_length_first(string vin, string code)
    {
        Assert.Equal(code, await FailsWith(Input(vin: vin), "Vin"));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2_000_001)]
    public async Task An_odometer_outside_0_to_2_million_fails(int odometerKm)
    {
        Assert.Equal(VehicleRuleCodes.OdometerRange, await FailsWith(Input(odometerKm: odometerKm), "OdometerKm"));
    }

    [Theory]
    [InlineData(EngineType.Petrol)]
    [InlineData(EngineType.Hybrid)]
    public async Task A_fuel_grade_is_allowed_for_petrol_and_hybrid(EngineType engineType)
    {
        Assert.Equal(FuelGrade.Octane95, (await Prepare(Input(engineType: engineType, fuelGrade: FuelGrade.Octane95))).FuelGrade);
    }

    [Theory]
    [InlineData(EngineType.Diesel)]
    [InlineData(EngineType.Electric)]
    [InlineData(null)]
    public async Task A_fuel_grade_without_petrol_or_hybrid_fails(EngineType? engineType)
    {
        Assert.Equal(VehicleRuleCodes.FuelGradeNotAllowed, await FailsWith(Input(engineType: engineType, fuelGrade: FuelGrade.Octane91), "FuelGrade"));
    }

    // ---------- Transfer code (FR-14) ----------

    [Theory]
    [InlineData("1234 5678", "12345678")]
    [InlineData("١٢٣٤٥٦٧٨", "12345678")]
    [InlineData("  ", null)]
    public async Task The_transfer_code_is_cleaned(string code, string? expected)
    {
        Assert.Equal(expected, (await Prepare(Input(transferCode: code))).TransferCode);
    }

    [Theory]
    [InlineData("1234567")]
    [InlineData("123456789")]
    [InlineData("1234567a")]
    public async Task A_transfer_code_that_is_not_8_digits_fails(string code)
    {
        Assert.Equal(VehicleRuleCodes.TransferCodeFormat, await FailsWith(Input(transferCode: code), "TransferCode"));
    }

    // ---------- Plate first (D-78): the two narrow checks ----------

    private static VehicleForm BrokenOtherFields(string letters = "ا ب ح", string digits = "1234", string? transferCode = "12345678", string? nickname = "سيارتي") =>
        VehicleFormNormalizer.Normalize(Input(letters: letters, digits: digits, modelYear: 1900, vin: "SHORT", odometerKm: -1,
            fuelGrade: FuelGrade.Octane91, transferCode: transferCode, nickname: nickname, useListMake: false), transferCode);

    [Fact]
    public async Task A_valid_plate_passes_the_plate_check_even_when_every_other_field_is_wrong()
    {
        Assert.True(await Preparer().HasValidPlateAsync(BrokenOtherFields()));
    }

    [Theory]
    [InlineData("ابحد", "1234")]
    [InlineData("", "1234")]
    [InlineData("ابح", "0")]
    [InlineData("ابح", "12345")]
    public async Task An_invalid_plate_fails_the_plate_check(string letters, string digits)
    {
        Assert.False(await Preparer().HasValidPlateAsync(BrokenOtherFields(letters, digits)));
    }

    [Fact]
    public async Task The_plate_check_never_reads_the_lists()
    {
        await Preparer().HasValidPlateAsync(BrokenOtherFields());

        await references.DidNotReceiveWithAnyArgs().MakeExistsAsync(default);
        await references.DidNotReceiveWithAnyArgs().FindModelAsync(default);
    }

    [Fact]
    public async Task The_transfer_step_ignores_every_other_field()
    {
        await Preparer().ValidateTransferStepAsync(BrokenOtherFields());

        await references.DidNotReceiveWithAnyArgs().MakeExistsAsync(default);
    }

    [Theory]
    [InlineData("1234", "سيارتي", "TransferCode", VehicleRuleCodes.TransferCodeFormat)]
    [InlineData("1234567a", "سيارتي", "TransferCode", VehicleRuleCodes.TransferCodeFormat)]
    [InlineData("12345678", "1234567890123456789012345678901", "Nickname", VehicleRuleCodes.NicknameLength)]
    public async Task The_transfer_step_fails_only_on_the_code_or_the_nickname(string code, string nickname, string propertyName, string errorCode)
    {
        var error = await Assert.ThrowsAsync<ValidationException>(() => Preparer().ValidateTransferStepAsync(BrokenOtherFields(transferCode: code, nickname: nickname)));

        var failure = Assert.Single(error.Errors);
        Assert.Equal(propertyName, failure.PropertyName);
        Assert.Equal(errorCode, failure.ErrorCode);
    }

    [Fact]
    public void Normalize_cleans_without_validating()
    {
        var form = Preparer().Normalize(Input(letters: "a b j", digits: "٠١٢", modelYear: 1900, transferCode: "١٢٣٤ ٥٦٧٨"), "١٢٣٤ ٥٦٧٨");

        Assert.Equal("ابح", form.PlateLetters);
        Assert.Equal("12", form.PlateDigits);
        Assert.Equal("12345678", form.TransferCode);
        Assert.Equal(1900, form.ModelYear);
    }

    // ---------- Lists (InvalidReference), after the field rules ----------

    [Fact]
    public async Task An_unknown_make_fails_with_InvalidReference_on_makeId()
    {
        var error = await TestData.ThrowsAppException(() => Prepare(Input(makeId: Guid.NewGuid())));

        Assert.Equal(VehicleErrorCodes.InvalidReference, error.Code);
        Assert.Equal("makeId", error.Details["field"]);
    }

    [Fact]
    public async Task A_model_of_another_make_fails_with_InvalidReference_on_modelId()
    {
        var error = await TestData.ThrowsAppException(() => Prepare(Input(modelId: OtherMakeModelId)));

        Assert.Equal("modelId", error.Details["field"]);
    }

    [Fact]
    public async Task An_unknown_model_fails_with_InvalidReference_on_modelId()
    {
        var error = await TestData.ThrowsAppException(() => Prepare(Input(modelId: Guid.NewGuid())));

        Assert.Equal("modelId", error.Details["field"]);
    }

    [Fact]
    public async Task A_listed_model_with_a_written_make_fails_with_InvalidReference()
    {
        var error = await TestData.ThrowsAppException(() => Prepare(Input(makeOtherName: "شيري", modelId: CamryId, useListMake: false)));

        Assert.Equal("modelId", error.Details["field"]);
    }

    [Fact]
    public async Task Field_rules_come_before_the_list_check()
    {
        await Assert.ThrowsAsync<ValidationException>(() => Prepare(Input(makeId: Guid.NewGuid(), modelYear: 1900)));

        await references.DidNotReceiveWithAnyArgs().MakeExistsAsync(default);
    }
}
