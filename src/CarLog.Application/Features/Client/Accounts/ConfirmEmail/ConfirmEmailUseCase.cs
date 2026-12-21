using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeVerifier;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.ConfirmEmail.Dto;
using CarLog.Domain.Enums;
using FluentValidation;

namespace CarLog.Application.Features.Client.Accounts.ConfirmEmail;

/// <summary>
/// Default implementation of <see cref="IConfirmEmailUseCase"/>.
/// </summary>
internal sealed class ConfirmEmailUseCase(
    IUserRepository users,
    IUnitOfWork unitOfWork,
    IOneTimeCodeVerifier oneTimeCodeVerifier,
    IValidator<ConfirmEmailInDto> validator,
    TimeProvider timeProvider) : IConfirmEmailUseCase
{
    /// <inheritdoc />
    public async Task<ConfirmEmailOutDto> ExecuteAsync(ConfirmEmailInDto input, CancellationToken cancellationToken = default)
    {
        // Clean the input, then validate
        var normalized = input with
        {
            Email = InputNormalizer.NormalizeEmail(input.Email),
            Code = InputNormalizer.NormalizeCode(input.Code)
        };
        await validator.ValidateAndThrowAsync(normalized, cancellationToken);

        // No account means no code to check
        var user = await users.GetByEmailAsync(normalized.Email, cancellationToken)
            ?? throw new AppException(AccountErrorCodes.CodeExpired, ErrorKind.InvalidRequest);

        // Already confirmed, for example from another tab
        if (user.IsEmailConfirmed)
        {
            throw new AppException(AccountErrorCodes.EmailAlreadyConfirmed, ErrorKind.Conflict);
        }

        // Check the code; a wrong code throws
        await oneTimeCodeVerifier.VerifyAsync(user, OneTimeCodePurpose.EmailConfirmation, normalized.Code, cancellationToken);

        // Confirm and save the used code with it; no automatic sign-in (D-9)
        user.ConfirmEmail(timeProvider.GetUtcNow().UtcDateTime);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new ConfirmEmailOutDto();
    }
}
