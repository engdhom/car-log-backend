using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeSender;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.Register.Dto;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using FluentValidation;

namespace CarLog.Application.Features.Client.Accounts.Register;

/// <summary>
/// Default implementation of <see cref="IRegisterUseCase"/>.
/// </summary>
internal sealed class RegisterUseCase(
    IUserRepository users,
    ILegalDocumentRepository legalDocuments,
    ILegalDocumentAcceptanceRepository legalDocumentAcceptances,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IOneTimeCodeSender oneTimeCodeSender,
    IValidator<RegisterInDto> validator,
    TimeProvider timeProvider) : IRegisterUseCase
{
    /// <inheritdoc />
    public async Task<RegisterOutDto> ExecuteAsync(RegisterInDto input, CancellationToken cancellationToken = default)
    {
        // Clean the input, then validate; throws ValidationException on failure
        var normalized = input with
        {
            FullName = InputNormalizer.NormalizeFullName(input.FullName),
            Email = InputNormalizer.NormalizeEmail(input.Email),
            Password = InputNormalizer.NormalizePassword(input.Password),
            ConfirmPassword = InputNormalizer.NormalizePassword(input.ConfirmPassword)
        };
        await validator.ValidateAndThrowAsync(normalized, cancellationToken);

        // The current Terms and Privacy versions, chosen by the server (D-23)
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var terms = await legalDocuments.GetCurrentAsync(LegalDocumentKind.Terms, now, cancellationToken)
            ?? throw new InvalidOperationException("No published Terms and Conditions.");
        var privacy = await legalDocuments.GetCurrentAsync(LegalDocumentKind.Privacy, now, cancellationToken)
            ?? throw new InvalidOperationException("No published Privacy Policy.");

        // A confirmed email cannot register again
        var user = await users.GetByEmailAsync(normalized.Email, cancellationToken);
        if (user is { IsEmailConfirmed: true })
        {
            throw new AppException(AccountErrorCodes.EmailAlreadyRegistered, ErrorKind.Conflict);
        }

        // New account, or replace the name and password of the unconfirmed one (D-4, D-30, D-31)
        var passwordHash = passwordHasher.Hash(normalized.Password);
        if (user is null)
        {
            user = User.Register(normalized.FullName, normalized.Email, passwordHash);
            await users.AddAsync(user, cancellationToken);
        }
        else
        {
            user.ReplaceRegistration(normalized.FullName, passwordHash);
        }

        // Record the consent to each current document; earlier rows stay as history
        await legalDocumentAcceptances.AddAsync(LegalDocumentAcceptance.Record(user.Id, terms.Id), cancellationToken);
        await legalDocumentAcceptances.AddAsync(LegalDocumentAcceptance.Record(user.Id, privacy.Id), cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Send a confirmation code unless the cooldown or the hourly limit applies
        var codeResult = await oneTimeCodeSender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation, cancellationToken);

        return new RegisterOutDto(user.Email, codeResult.Status, codeResult.ResendAvailableInSeconds);
    }
}
