using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Accounts.ResetPassword.Dto;

namespace CarLog.Application.Features.Client.Accounts.ResetPassword;

/// <summary>
/// Sets a new password with a reset code and ends every session (FR-7 step 2).
/// </summary>
public interface IResetPasswordUseCase : IUseCase<ResetPasswordInDto, ResetPasswordOutDto>;
