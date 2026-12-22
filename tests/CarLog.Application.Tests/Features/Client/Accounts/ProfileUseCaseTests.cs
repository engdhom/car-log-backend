using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.Common.ProfileReader;
using CarLog.Application.Features.Client.Accounts.UpdateProfile;
using CarLog.Application.Features.Client.Accounts.UpdateProfile.Dto;
using CarLog.Application.Tests.Support;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using FluentValidation;
using NSubstitute;

namespace CarLog.Application.Tests.Features.Client.Accounts;

/// <summary>Reading and updating the profile: locations, mobile and completion (FR-5, FR-6, D-13, D-36).</summary>
public sealed class ProfileUseCaseTests
{
    private readonly IUserRepository users = Substitute.For<IUserRepository>();
    private readonly ILocationRepository locations = Substitute.For<ILocationRepository>();
    private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly User user = TestData.ConfirmedUser();
    private readonly Country saudiArabia = Location<Country>("السعودية").With(nameof(Country.CallingCode), "+966");
    private readonly Country egypt = Location<Country>("مصر").With(nameof(Country.CallingCode), "+20");
    private readonly Region riyadhRegion;
    private readonly City riyadh;

    public ProfileUseCaseTests()
    {
        riyadhRegion = Location<Region>("منطقة الرياض").With(nameof(Region.CountryId), saudiArabia.Id);
        riyadh = Location<City>("الرياض").With(nameof(City.RegionId), riyadhRegion.Id);
        users.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        locations.FindCountryAsync(saudiArabia.Id, Arg.Any<CancellationToken>()).Returns(saudiArabia);
        locations.FindCountryAsync(egypt.Id, Arg.Any<CancellationToken>()).Returns(egypt);
        locations.FindRegionAsync(riyadhRegion.Id, Arg.Any<CancellationToken>()).Returns(riyadhRegion);
        locations.FindCityAsync(riyadh.Id, Arg.Any<CancellationToken>()).Returns(riyadh);
        locations.CountryHasRegionsAsync(saudiArabia.Id, Arg.Any<CancellationToken>()).Returns(true);
        locations.CountryHasRegionsAsync(egypt.Id, Arg.Any<CancellationToken>()).Returns(false);
        locations.GetCallingCodesAsync(Arg.Any<CancellationToken>()).Returns(KnownCallingCodes);
    }

    /// <summary>The calling codes the country list knows in these tests; +1868 shares its start with +1.</summary>
    private static readonly IReadOnlyList<string> KnownCallingCodes = ["+1", "+20", "+39", "+44", "+966", "+971", "+1868"];

    private static TLocation Location<TLocation>(string nameAr) where TLocation : class =>
        EntityFactory.Create<TLocation>().With("NameAr", nameAr).With("NameEn", nameAr);

    private UpdateProfileUseCase UpdateUseCase() =>
        new(users, locations, unitOfWork, new ProfileReader(locations), new UpdateProfileValidator());

    private UpdateProfileInDto Input(Guid? countryId = null, Guid? regionId = null, Guid? cityId = null,
        string? phoneNumber = null, Gender? gender = null, string fullName = "علي أحمد") =>
        new(user.Id, fullName, countryId, regionId, cityId, phoneNumber, gender);

    // Reading

    [Fact]
    public async Task An_empty_profile_counts_0_of_5()
    {
        var profile = await new ProfileReader(locations).ReadAsync(user);

        Assert.Equal((0, 5), (profile.CompletedOptionalCount, profile.TotalOptionalCount));
        Assert.Equal(TestData.Email, profile.Email);
    }

    [Fact]
    public async Task A_full_Saudi_profile_counts_5_of_5_with_location_names()
    {
        var profile = await UpdateUseCase().ExecuteAsync(Input(saudiArabia.Id, riyadhRegion.Id, riyadh.Id, "+966 0512345678", Gender.Female));

        Assert.Equal((5, 5), (profile.CompletedOptionalCount, profile.TotalOptionalCount));
        Assert.Equal("الرياض", profile.City?.NameAr);
        Assert.Equal("+966512345678", profile.PhoneNumber);
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_country_without_regions_counts_out_of_3_D36()
    {
        var profile = await UpdateUseCase().ExecuteAsync(Input(egypt.Id, gender: Gender.Male));

        Assert.Equal((2, 3), (profile.CompletedOptionalCount, profile.TotalOptionalCount));
    }

    [Fact]
    public async Task Saving_empty_optional_fields_clears_them()
    {
        user.UpdateProfile("علي أحمد", saudiArabia.Id, riyadhRegion.Id, riyadh.Id, "+966512345678", Gender.Male);

        var profile = await UpdateUseCase().ExecuteAsync(Input(phoneNumber: "  "));

        Assert.Equal(0, profile.CompletedOptionalCount);
        Assert.Null(user.PhoneNumber);
        Assert.Null(user.CountryId);
    }

    // Locations must exist and follow each other

    [Fact]
    public async Task An_unknown_country_is_InvalidLocation()
    {
        var error = await TestData.ThrowsAppException(() => UpdateUseCase().ExecuteAsync(Input(countryId: Guid.NewGuid())));

        Assert.Equal((AccountErrorCodes.InvalidLocation, "countryId"), (error.Code, error.Details["field"]));
        await unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task A_region_without_a_country_is_InvalidLocation()
    {
        var error = await TestData.ThrowsAppException(() => UpdateUseCase().ExecuteAsync(Input(regionId: riyadhRegion.Id)));

        Assert.Equal("regionId", error.Details["field"]);
    }

    [Fact]
    public async Task A_region_of_another_country_is_InvalidLocation()
    {
        var error = await TestData.ThrowsAppException(() => UpdateUseCase().ExecuteAsync(Input(egypt.Id, riyadhRegion.Id)));

        Assert.Equal((AccountErrorCodes.InvalidLocation, ErrorKind.InvalidRequest, "regionId"), (error.Code, error.Kind, error.Details["field"]));
    }

    [Fact]
    public async Task A_city_without_a_region_is_InvalidLocation()
    {
        var error = await TestData.ThrowsAppException(() => UpdateUseCase().ExecuteAsync(Input(saudiArabia.Id, cityId: riyadh.Id)));

        Assert.Equal("cityId", error.Details["field"]);
    }

    [Fact]
    public async Task A_city_of_another_region_is_InvalidLocation()
    {
        var otherRegion = Location<Region>("منطقة مكة").With(nameof(Region.CountryId), saudiArabia.Id);
        locations.FindRegionAsync(otherRegion.Id, Arg.Any<CancellationToken>()).Returns(otherRegion);

        var error = await TestData.ThrowsAppException(() => UpdateUseCase().ExecuteAsync(Input(saudiArabia.Id, otherRegion.Id, riyadh.Id)));

        Assert.Equal("cityId", error.Details["field"]);
    }

    [Fact]
    public async Task A_token_for_a_missing_user_is_SessionExpired()
    {
        users.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns((User?)null);

        var error = await TestData.ThrowsAppException(() => UpdateUseCase().ExecuteAsync(Input()));

        Assert.Equal((AccountErrorCodes.SessionExpired, ErrorKind.Unauthorized), (error.Code, error.Kind));
    }

    // Mobile number (D-13) and gender

    [Theory]
    [InlineData("+966512345678")]
    [InlineData("+966 05 1234 5678")]
    [InlineData("+966966512345678")]
    [InlineData("+966٥١٢٣٤٥٦٧٨")]
    [InlineData("+201001234567")]
    [InlineData("+12025550123")]
    public async Task Valid_numbers_with_their_country_code_are_saved(string phoneNumber)
    {
        var profile = await UpdateUseCase().ExecuteAsync(Input(phoneNumber: phoneNumber));

        Assert.StartsWith("+", profile.PhoneNumber);
    }

    [Theory]
    [InlineData("0512345678")]          // no country code
    [InlineData("+966412345678")]       // Saudi but not a mobile (must start with 5)
    [InlineData("+96651234567")]        // Saudi, one digit short
    [InlineData("+9665123456789")]      // Saudi, one digit long
    [InlineData("+0123456789")]         // country code cannot start with 0
    [InlineData("+1234567")]            // too short for E.164
    [InlineData("+1234567890123456")]   // too long for E.164
    [InlineData("+96651234567a")]
    public async Task Invalid_numbers_fail_with_PhoneNumberInvalid(string phoneNumber)
    {
        var error = await Assert.ThrowsAsync<ValidationException>(() => UpdateUseCase().ExecuteAsync(Input(phoneNumber: phoneNumber)));

        Assert.Contains(error.Errors, failure => failure.ErrorCode == ValidationRuleCodes.PhoneNumberInvalid);
    }

    [Theory]
    [InlineData("+281234567890")]       // +28 is not a calling code
    [InlineData("+9991234567")]         // +999 is not a calling code
    [InlineData("+2101234567")]         // +21 is not known, even though +20 and +2... look close
    public async Task A_number_with_an_unknown_calling_code_fails_with_PhoneNumberInvalid_and_is_not_saved(string phoneNumber)
    {
        var error = await Assert.ThrowsAsync<ValidationException>(() => UpdateUseCase().ExecuteAsync(Input(phoneNumber: phoneNumber)));

        var failure = Assert.Single(error.Errors);
        Assert.Equal(nameof(UpdateProfileInDto.PhoneNumber), failure.PropertyName);
        Assert.Equal(ValidationRuleCodes.PhoneNumberInvalid, failure.ErrorCode);
        await unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task A_Saudi_number_does_not_read_the_calling_codes()
    {
        await UpdateUseCase().ExecuteAsync(Input(phoneNumber: "+966512345678"));

        await locations.DidNotReceiveWithAnyArgs().GetCallingCodesAsync(default);
    }

    [Fact]
    public async Task No_number_does_not_read_the_calling_codes()
    {
        await UpdateUseCase().ExecuteAsync(Input(phoneNumber: null));

        await locations.DidNotReceiveWithAnyArgs().GetCallingCodesAsync(default);
    }

    // The national zero after the calling code (D-79)

    [Theory]
    [InlineData("+20 0100 123 4567", "+201001234567")]
    [InlineData("+2001001234567", "+201001234567")]
    [InlineData("+44 07911 123456", "+447911123456")]
    [InlineData("+971 050 123 4567", "+971501234567")]
    [InlineData("+1 0212 555 0100", "+12125550100")]
    [InlineData("+201001234567", "+201001234567")]
    [InlineData("+٢٠ ٠١٠٠١٢٣٤٥٦٧", "+201001234567")]
    public async Task One_national_zero_after_the_calling_code_is_removed_and_saved(string phoneNumber, string expected)
    {
        var profile = await UpdateUseCase().ExecuteAsync(Input(phoneNumber: phoneNumber));

        Assert.Equal(expected, profile.PhoneNumber);
        Assert.Equal(expected, user.PhoneNumber);
    }

    [Fact]
    public async Task Only_one_zero_is_removed()
    {
        var profile = await UpdateUseCase().ExecuteAsync(Input(phoneNumber: "+20 00100 1234567"));

        Assert.Equal("+2001001234567", profile.PhoneNumber);
    }

    [Theory]
    [InlineData("+39 06 1234 5678", "+390612345678")]
    [InlineData("+39 333 123 4567", "+393331234567")]
    public async Task Italy_keeps_its_leading_zero(string phoneNumber, string expected)
    {
        var profile = await UpdateUseCase().ExecuteAsync(Input(phoneNumber: phoneNumber));

        Assert.Equal(expected, profile.PhoneNumber);
    }

    [Fact]
    public async Task The_longest_matching_code_decides_where_the_national_zero_is()
    {
        var profile = await UpdateUseCase().ExecuteAsync(Input(phoneNumber: "+1868 0620 1234"));

        Assert.Equal("+18686201234", profile.PhoneNumber);
    }

    [Fact]
    public async Task A_Saudi_number_with_its_zero_is_still_cleaned_without_reading_the_codes()
    {
        var profile = await UpdateUseCase().ExecuteAsync(Input(phoneNumber: "+966 0512345678"));

        Assert.Equal("+966512345678", profile.PhoneNumber);
        await locations.DidNotReceiveWithAnyArgs().GetCallingCodesAsync(default);
    }

    [Fact]
    public async Task An_unknown_code_with_a_zero_still_fails_and_is_not_saved()
    {
        var error = await Assert.ThrowsAsync<ValidationException>(() => UpdateUseCase().ExecuteAsync(Input(phoneNumber: "+28 0123456789")));

        Assert.Equal(ValidationRuleCodes.PhoneNumberInvalid, Assert.Single(error.Errors).ErrorCode);
        Assert.Null(user.PhoneNumber);
    }

    [Fact]
    public async Task A_known_non_Saudi_code_reads_the_calling_codes_once()
    {
        await UpdateUseCase().ExecuteAsync(Input(phoneNumber: "+971501234567"));

        await locations.ReceivedWithAnyArgs(1).GetCallingCodesAsync(default);
    }

    [Fact]
    public async Task An_undefined_gender_fails_with_GenderInvalid()
    {
        var error = await Assert.ThrowsAsync<ValidationException>(() => UpdateUseCase().ExecuteAsync(Input(gender: (Gender)7)));

        Assert.Contains(error.Errors, failure => failure.ErrorCode == ValidationRuleCodes.GenderInvalid);
    }

    [Fact]
    public async Task The_name_follows_the_registration_rules_after_cleaning()
    {
        var profile = await UpdateUseCase().ExecuteAsync(Input(fullName: "  عـــلي   أحمد "));

        Assert.Equal("علي أحمد", profile.FullName);
    }
}
