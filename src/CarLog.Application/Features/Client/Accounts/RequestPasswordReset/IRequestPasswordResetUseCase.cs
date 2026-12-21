using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Accounts.RequestPasswordReset.Dto;

namespace CarLog.Application.Features.Client.Accounts.RequestPasswordReset;

/// <summary>
/// Sends a password reset code when the email belongs to an account (FR-7 step 1).
/// </summary>
public interface IRequestPasswordResetUseCase : IUseCase<RequestPasswordResetInDto, RequestPasswordResetOutDto>;
