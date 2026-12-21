namespace CarLog.Application.Common.Enums;

/// <summary>
/// What happened to the confirmation or reset code a request asked for.
/// </summary>
public enum CodeDeliveryStatus
{
    /// <summary>A new code was created and the email was sent.</summary>
    Sent,

    /// <summary>A new code was created but the email could not be sent (D-25).</summary>
    SendFailed,

    /// <summary>No new code, because the 120-second cooldown is running; the previous code stays valid (D-30).</summary>
    PreviousCodeStillValid,

    /// <summary>No new code, because the hourly limit of 5 codes is reached (D-34).</summary>
    HourlyLimitReached
}
