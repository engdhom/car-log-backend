using System.Text.Json;
using CarLog.Application.Common.Errors;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CarLog.Api.Shared.ExceptionHandling;

/// <summary>
/// Turns every unhandled exception into one ProblemDetails shape with a stable "code".
/// </summary>
internal sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    /// <summary>Code returned for failed input validation.</summary>
    internal const string ValidationFailedCode = "ValidationFailed";

    /// <summary>Code returned when the body or a route value cannot be read.</summary>
    internal const string InvalidRequestBodyCode = "InvalidRequestBody";

    /// <summary>Code returned for any error that is not expected.</summary>
    internal const string UnexpectedErrorCode = "UnexpectedError";

    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // Build the response body for the exception type
        var problemDetails = exception switch
        {
            ValidationException validationException => CreateValidationProblem(validationException),
            AppException appException => CreateBusinessProblem(appException),
            BadHttpRequestException badRequestException => CreateBadRequestProblem(badRequestException),
            _ => CreateUnexpectedProblem(exception)
        };

        // Write it with the matching status code, and Retry-After when the error says how long to wait
        httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
        if (exception is AppException { Kind: ErrorKind.TooManyRequests } limitException
            && TryGetRetryAfterSeconds(limitException, out var retryAfterSeconds))
        {
            httpContext.Response.Headers.RetryAfter = retryAfterSeconds.ToString();
        }

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problemDetails
        });
    }

    /// <summary>400 with the failed rule codes grouped by camelCase field name.</summary>
    private static ProblemDetails CreateValidationProblem(ValidationException validationException)
    {
        // Group rule codes by field so the client can show each error under its own field
        var errors = validationException.Errors
            .GroupBy(failure => JsonNamingPolicy.CamelCase.ConvertName(failure.PropertyName))
            .ToDictionary(
                group => group.Key,
                group => group.Select(failure => failure.ErrorCode).Distinct().ToArray());

        var problemDetails = new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "One or more validation errors occurred."
        };
        problemDetails.Extensions["code"] = ValidationFailedCode;

        return problemDetails;
    }

    /// <summary>The status of the error kind, with the code and details as extensions.</summary>
    private static ProblemDetails CreateBusinessProblem(AppException appException)
    {
        var problemDetails = new ProblemDetails
        {
            Status = ToStatusCode(appException.Kind),
            Title = appException.Code
        };

        // Stable code first, then any extra values such as attemptsLeft
        problemDetails.Extensions["code"] = appException.Code;
        foreach (var detail in appException.Details)
        {
            problemDetails.Extensions[detail.Key] = detail.Value;
        }

        return problemDetails;
    }

    /// <summary>400 for a body that is not valid JSON or does not fit the expected shape.</summary>
    private static ProblemDetails CreateBadRequestProblem(BadHttpRequestException badRequestException)
    {
        var problemDetails = new ProblemDetails
        {
            Status = badRequestException.StatusCode,
            Title = "The request could not be read."
        };
        problemDetails.Extensions["code"] = InvalidRequestBodyCode;

        return problemDetails;
    }

    /// <summary>500 without internal details; the exception is logged.</summary>
    private ProblemDetails CreateUnexpectedProblem(Exception exception)
    {
        // Log the full exception for the team, never return it to the client
        logger.LogError(exception, "Unhandled exception");

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "An unexpected error occurred."
        };
        problemDetails.Extensions["code"] = UnexpectedErrorCode;

        return problemDetails;
    }

    /// <summary>Reads retryAfterSeconds, or retryAfterMinutes converted to seconds, from the error details.</summary>
    private static bool TryGetRetryAfterSeconds(AppException appException, out int seconds)
    {
        if (appException.Details.TryGetValue("retryAfterSeconds", out var secondsValue) && secondsValue is int secondsNumber)
        {
            seconds = secondsNumber;
            return true;
        }

        if (appException.Details.TryGetValue("retryAfterMinutes", out var minutesValue) && minutesValue is int minutesNumber)
        {
            seconds = minutesNumber * 60;
            return true;
        }

        seconds = 0;
        return false;
    }

    /// <summary>Maps an error kind to its HTTP status code.</summary>
    private static int ToStatusCode(ErrorKind kind) => kind switch
    {
        ErrorKind.InvalidRequest => StatusCodes.Status400BadRequest,
        ErrorKind.Unauthorized => StatusCodes.Status401Unauthorized,
        ErrorKind.Forbidden => StatusCodes.Status403Forbidden,
        ErrorKind.NotFound => StatusCodes.Status404NotFound,
        ErrorKind.Conflict => StatusCodes.Status409Conflict,
        ErrorKind.TooManyRequests => StatusCodes.Status429TooManyRequests,
        _ => StatusCodes.Status500InternalServerError
    };
}
