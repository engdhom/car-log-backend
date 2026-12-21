namespace CarLog.Application.Common.Errors;

/// <summary>
/// The category of a business error. The API layer maps each kind to an HTTP status,
/// so the Application layer stays free of HTTP details.
/// </summary>
public enum ErrorKind
{
    /// <summary>The request breaks a business rule (HTTP 400).</summary>
    InvalidRequest,

    /// <summary>The caller is not identified (HTTP 401).</summary>
    Unauthorized,

    /// <summary>The caller is identified but not allowed (HTTP 403).</summary>
    Forbidden,

    /// <summary>The requested item does not exist (HTTP 404).</summary>
    NotFound,

    /// <summary>The request conflicts with the current state (HTTP 409).</summary>
    Conflict,

    /// <summary>The caller must wait before trying again (HTTP 429).</summary>
    TooManyRequests
}
