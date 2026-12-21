using CarLog.Application.Common.Enums;

namespace CarLog.Application.Features.Client.Accounts.Register.Dto;

/// <summary>
/// Result of creating an account: where the code went and when it can be requested again.
/// </summary>
/// <param name="Email">The normalised email the code was sent to.</param>
/// <param name="CodeDeliveryStatus">What happened to the confirmation code.</param>
/// <param name="ResendAvailableInSeconds">Seconds until "Resend" is allowed.</param>
public sealed record RegisterOutDto(string Email, CodeDeliveryStatus CodeDeliveryStatus, int ResendAvailableInSeconds);
