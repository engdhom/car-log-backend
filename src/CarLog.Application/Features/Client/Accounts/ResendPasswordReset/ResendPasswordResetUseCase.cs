using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Enums;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeSender;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.ResendPasswordReset.Dto;
using CarLog.Domain.Enums;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace CarLog.Application.Features.Client.Accounts.ResendPasswordReset;

/// <summary>
/// Default implementation of <see cref="IResendPasswordResetUseCase"/>.
/// </summary>
internal sealed class ResendPasswordResetUseCase(
    IUserRepository users,
    IOneTimeCodeSender oneTimeCodeSender,
    IValidator<ResendPasswordResetInDto> validator,
    IOptions<AccountOptions> accountOptions) : IResendPasswordResetUseCase
{
    /// <inheritdoc />
    public async Task<ResendPasswordResetOutDto> ExecuteAsync(ResendPasswordResetInDto input, CancellationToken cancellationToken = default)
    {
        // Clean the input, then validate
        var normalized = input with { Email = InputNormalizer.NormalizeEmail(input.Email) };
        await validator.ValidateAndThrowAsync(normalized, cancellationToken);

        // An unknown email gets the normal answer and no email (D-18)
        var user = await users.GetByEmailAsync(normalized.Email, cancellationToken);
        if (user is null)
        {
            return new ResendPasswordResetOutDto(CodeDeliveryStatus.Sent, (int)accountOptions.Value.CodeResendCooldown.TotalSeconds);
        }

        // Issue the code; only here the limits are shown to the user (FR-7)
        var codeResult = await oneTimeCodeSender.IssueAsync(user, OneTimeCodePurpose.PasswordReset, cancellationToken);
        CodeResendGuard.ThrowIfRefused(codeResult);

        return new ResendPasswordResetOutDto(codeResult.Status, codeResult.ResendAvailableInSeconds);
    }
}
