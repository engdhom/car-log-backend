namespace CarLog.Application.Common.Errors;

/// <summary>
/// A business error with a stable code that clients map to their own text.
/// </summary>
/// <param name="code">The stable error code, for example "InvalidCredentials".</param>
/// <param name="kind">The error category, mapped to an HTTP status by the API layer.</param>
/// <param name="details">Extra values the client needs, for example "attemptsLeft".</param>
/// <param name="innerException">The technical exception behind the error, if any.</param>
public sealed class AppException(
    string code,
    ErrorKind kind,
    IReadOnlyDictionary<string, object>? details = null,
    Exception? innerException = null) : Exception(code, innerException)
{
    /// <summary>The stable error code.</summary>
    public string Code { get; } = code;

    /// <summary>The error category.</summary>
    public ErrorKind Kind { get; } = kind;

    /// <summary>Extra values returned to the client with the error.</summary>
    public IReadOnlyDictionary<string, object> Details { get; } = details ?? new Dictionary<string, object>();
}
