using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Enums;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeSender;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.ResendEmailConfirmation.Dto;
using CarLog.Domain.Enums;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace CarLog.Application.Features.Client.Accounts.ResendEmailConfirmation;

/// <summary>
/// Default implementation of <see cref="IResendEmailConfirmationUseCase"/>.
/// </summary>
internal sealed class ResendEmailConfirmationUseCase(
    IUserRepository users,
    IOneTimeCodeSender oneTimeCodeSender,
    IValidator<ResendEmailConfirmationInDto> validator,
    IOptions<AccountOptions> accountOptions) : IResendEmailConfirmationUseCase
{
    /// <inheritdoc />
    public async Task<ResendEmailConfirmationOutDto> ExecuteAsync(
        ResendEmailConfirmationInDto input,
        CancellationToken cancellationToken = default)
    {
        // Clean the input, then validate
        var normalized = input with { Email = InputNormalizer.NormalizeEmail(input.Email) };
        await validator.ValidateAndThrowAsync(normalized, cancellationToken);

        // An unknown email gets the normal answer and no email, so the page reveals nothing
        var user = await users.GetByEmailAsync(normalized.Email, cancellationToken);
        if (user is null)
        {
            return new ResendEmailConfirmationOutDto(CodeDeliveryStatus.Sent, (int)accountOptions.Value.CodeResendCooldown.TotalSeconds);
        }

        // Nothing to confirm
        if (user.IsEmailConfirmed)
        {
            throw new AppException(AccountErrorCodes.EmailAlreadyConfirmed, ErrorKind.Conflict);
        }

        // Issue the code; the cooldown and the hourly limit become 429 errors
        var codeResult = await oneTimeCodeSender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation, cancellationToken);
        CodeResendGuard.ThrowIfRefused(codeResult);

        return new ResendEmailConfirmationOutDto(codeResult.Status, codeResult.ResendAvailableInSeconds);
    }
}
