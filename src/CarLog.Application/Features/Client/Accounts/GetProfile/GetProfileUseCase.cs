using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common.ProfileReader;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.GetProfile.Dto;

namespace CarLog.Application.Features.Client.Accounts.GetProfile;

/// <summary>
/// Default implementation of <see cref="IGetProfileUseCase"/>.
/// </summary>
internal sealed class GetProfileUseCase(IUserRepository users, IProfileReader profileReader) : IGetProfileUseCase
{
    /// <inheritdoc />
    public async Task<ProfileOutDto> ExecuteAsync(GetProfileInDto input, CancellationToken cancellationToken = default)
    {
        // A token for a missing user means the session is no longer valid
        var user = await users.GetByIdAsync(input.UserId, cancellationToken)
            ?? throw new AppException(AccountErrorCodes.SessionExpired, ErrorKind.Unauthorized);

        return await profileReader.ReadAsync(user, cancellationToken);
    }
}
