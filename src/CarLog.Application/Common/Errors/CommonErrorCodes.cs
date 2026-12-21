namespace CarLog.Application.Common.Errors;

/// <summary>
/// Error codes that any use case can meet.
/// </summary>
public static class CommonErrorCodes
{
    /// <summary>A parallel request changed or inserted the same data first.</summary>
    public const string ConcurrencyConflict = "ConcurrencyConflict";
}
