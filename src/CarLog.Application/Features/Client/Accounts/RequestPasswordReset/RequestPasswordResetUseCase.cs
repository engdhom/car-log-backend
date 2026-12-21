using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeSender;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.RequestPasswordReset.Dto;
using CarLog.Domain.Enums;
using FluentValidation;

namespace CarLog.Application.Features.Client.Accounts.RequestPasswordReset;

/// <summary>
/// Default implementation of <see cref="IRequestPasswordResetUseCase"/>.
/// </summary>
internal sealed class RequestPasswordResetUseCase(
    IUserRepository users,
    IOneTimeCodeSender oneTimeCodeSender,
    IValidator<RequestPasswordResetInDto> validator) : IRequestPasswordResetUseCase
{
    /// <inheritdoc />
    public async Task<RequestPasswordResetOutDto> ExecuteAsync(RequestPasswordResetInDto input, CancellationToken cancellationToken = default)
    {
        // Clean the input, then validate
        var normalized = input with { Email = InputNormalizer.NormalizeEmail(input.Email) };
        await validator.ValidateAndThrowAsync(normalized, cancellationToken);

        // Send only to an existing account, confirmed or not; the limits are not revealed here (D-18)
        var user = await users.GetByEmailAsync(normalized.Email, cancellationToken);
        if (user is not null)
        {
            await oneTimeCodeSender.IssueAsync(user, OneTimeCodePurpose.PasswordReset, cancellationToken);
        }

        return new RequestPasswordResetOutDto();
    }
}
