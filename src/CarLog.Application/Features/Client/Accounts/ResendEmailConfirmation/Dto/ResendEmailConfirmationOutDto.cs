using CarLog.Application.Common.Enums;

namespace CarLog.Application.Features.Client.Accounts.ResendEmailConfirmation.Dto;

/// <summary>
/// Result of "Resend": whether the email went out and when "Resend" is allowed again.
/// </summary>
/// <param name="CodeDeliveryStatus">Sent or SendFailed.</param>
/// <param name="ResendAvailableInSeconds">Seconds until "Resend" is allowed.</param>
public sealed record ResendEmailConfirmationOutDto(CodeDeliveryStatus CodeDeliveryStatus, int ResendAvailableInSeconds);
