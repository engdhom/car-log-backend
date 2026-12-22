using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common.ProfileReader;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.UpdateProfile.Dto;
using FluentValidation;
using FluentValidation.Results;

namespace CarLog.Application.Features.Client.Accounts.UpdateProfile;

/// <summary>
/// Default implementation of <see cref="IUpdateProfileUseCase"/>.
/// </summary>
internal sealed class UpdateProfileUseCase(
    IUserRepository users,
    ILocationRepository locations,
    IUnitOfWork unitOfWork,
    IProfileReader profileReader,
    IValidator<UpdateProfileInDto> validator) : IUpdateProfileUseCase
{
    /// <summary>The Saudi calling code; Saudi numbers have their own exact rule.</summary>
    private const string SaudiCallingCode = "+966";

    /// <summary>Italy keeps its leading zero in the international number (D-79).</summary>
    private const string ItalyCallingCode = "+39";

    /// <inheritdoc />
    public async Task<ProfileOutDto> ExecuteAsync(UpdateProfileInDto input, CancellationToken cancellationToken = default)
    {
        // Clean the input, drop the national zero after a known calling code (D-79), then validate
        var phoneNumber = InputNormalizer.NormalizePhoneNumber(input.PhoneNumber);
        var callingCode = await FindCallingCodeAsync(phoneNumber, cancellationToken);
        var normalized = input with
        {
            FullName = InputNormalizer.NormalizeFullName(input.FullName),
            PhoneNumber = RemoveNationalZero(phoneNumber, callingCode)
        };
        await validator.ValidateAndThrowAsync(normalized, cancellationToken);

        // A token for a missing user means the session is no longer valid
        var user = await users.GetByIdAsync(normalized.UserId, cancellationToken)
            ?? throw new AppException(AccountErrorCodes.SessionExpired, ErrorKind.Unauthorized);

        // Each location must exist and belong to the one above it
        await EnsureLocationsMatchAsync(normalized, cancellationToken);

        // A number from outside Saudi Arabia must start with a known calling code (BUG-WEB-01)
        if (normalized.PhoneNumber is not null && !IsSaudi(normalized.PhoneNumber) && callingCode is null)
        {
            throw new ValidationException([
                new ValidationFailure(nameof(UpdateProfileInDto.PhoneNumber), "The number starts with no known calling code.")
                {
                    ErrorCode = ValidationRuleCodes.PhoneNumberInvalid
                }
            ]);
        }

        // Replace and save
        user.UpdateProfile(
            normalized.FullName,
            normalized.CountryId,
            normalized.RegionId,
            normalized.CityId,
            normalized.PhoneNumber,
            normalized.Gender);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await profileReader.ReadAsync(user, cancellationToken);
    }

    /// <summary>Throws InvalidLocation naming the first wrong field (FR-6).</summary>
    private async Task EnsureLocationsMatchAsync(UpdateProfileInDto input, CancellationToken cancellationToken)
    {
        // Country: must exist; a region needs a country
        if (input.CountryId is { } countryId)
        {
            if (await locations.FindCountryAsync(countryId, cancellationToken) is null)
            {
                throw InvalidLocation("countryId");
            }
        }
        else if (input.RegionId is not null)
        {
            throw InvalidLocation("regionId");
        }

        // Region: must exist and belong to the country; a city needs a region
        if (input.RegionId is { } regionId)
        {
            var region = await locations.FindRegionAsync(regionId, cancellationToken);
            if (region is null || region.CountryId != input.CountryId)
            {
                throw InvalidLocation("regionId");
            }
        }
        else if (input.CityId is not null)
        {
            throw InvalidLocation("cityId");
        }

        // City: must exist and belong to the region
        if (input.CityId is { } cityId)
        {
            var city = await locations.FindCityAsync(cityId, cancellationToken);
            if (city is null || city.RegionId != input.RegionId)
            {
                throw InvalidLocation("cityId");
            }
        }
    }

    /// <summary>
    /// The longest country calling code the number starts with, or null for a Saudi number, no number, or an unknown code.
    /// Lengths per country are not known, so a known code followed by any 7 to 14 digits still passes.
    /// </summary>
    private async Task<string?> FindCallingCodeAsync(string? phoneNumber, CancellationToken cancellationToken)
    {
        if (phoneNumber is null || IsSaudi(phoneNumber))
        {
            return null;
        }

        var callingCodes = await locations.GetCallingCodesAsync(cancellationToken);

        return callingCodes
            .Where(callingCode => phoneNumber.StartsWith(callingCode, StringComparison.Ordinal))
            .MaxBy(callingCode => callingCode.Length);
    }

    /// <summary>Removes one national zero typed after the calling code, except for Italy (D-79).</summary>
    private static string? RemoveNationalZero(string? phoneNumber, string? callingCode)
    {
        if (phoneNumber is null || callingCode is null || callingCode == ItalyCallingCode)
        {
            return phoneNumber;
        }

        var nationalNumber = phoneNumber[callingCode.Length..];

        return nationalNumber.StartsWith('0') ? callingCode + nationalNumber[1..] : phoneNumber;
    }

    /// <summary>True for a number with the Saudi calling code, which has its own exact rule.</summary>
    private static bool IsSaudi(string phoneNumber) => phoneNumber.StartsWith(SaudiCallingCode, StringComparison.Ordinal);

    /// <summary>The error for a wrong location field.</summary>
    private static AppException InvalidLocation(string field) =>
        new(AccountErrorCodes.InvalidLocation, ErrorKind.InvalidRequest, new Dictionary<string, object> { ["field"] = field });
}
