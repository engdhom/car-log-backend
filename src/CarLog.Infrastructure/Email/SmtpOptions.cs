namespace CarLog.Infrastructure.Email;

/// <summary>
/// Mail server settings, bound from the "Smtp" configuration section.
/// </summary>
public sealed class SmtpOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Smtp";

    /// <summary>The mail server host name.</summary>
    public string Host { get; init; } = string.Empty;

    /// <summary>The mail server port.</summary>
    public int Port { get; init; }

    /// <summary>True to require TLS (STARTTLS or implicit TLS); false only for local development.</summary>
    public bool UseTls { get; init; } = true;

    /// <summary>The user name, or empty when the server needs no sign-in.</summary>
    public string UserName { get; init; } = string.Empty;

    /// <summary>The password, or empty when the server needs no sign-in.</summary>
    public string Password { get; init; } = string.Empty;

    /// <summary>The sender address.</summary>
    public string FromAddress { get; init; } = string.Empty;

    /// <summary>The sender display name.</summary>
    public string FromName { get; init; } = string.Empty;
}
