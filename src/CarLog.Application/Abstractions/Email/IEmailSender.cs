namespace CarLog.Application.Abstractions.Email;

/// <summary>
/// Sends plain-text emails.
/// </summary>
public interface IEmailSender
{
    /// <summary>Sends one email; throws when the mail server cannot be reached.</summary>
    Task SendAsync(string toAddress, string subject, string body, CancellationToken cancellationToken = default);
}
