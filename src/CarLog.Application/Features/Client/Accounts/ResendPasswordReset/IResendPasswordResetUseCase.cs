using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Accounts.ResendPasswordReset.Dto;

namespace CarLog.Application.Features.Client.Accounts.ResendPasswordReset;

/// <summary>
/// Asks for a new password reset code from step 2 (FR-7).
/// </summary>
public interface IResendPasswordResetUseCase : IUseCase<ResendPasswordResetInDto, ResendPasswordResetOutDto>;
