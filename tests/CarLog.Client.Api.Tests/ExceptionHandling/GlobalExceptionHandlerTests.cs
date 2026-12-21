using CarLog.Api.Shared.ExceptionHandling;
using CarLog.Application.Common.Errors;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace CarLog.Client.Api.Tests.ExceptionHandling;

/// <summary>Every error becomes ProblemDetails with a stable code and no internals (TC-G-04, TC-G-07, SEC-05).</summary>
public sealed class GlobalExceptionHandlerTests
{
    private readonly IProblemDetailsService problemDetailsService = Substitute.For<IProblemDetailsService>();
    private ProblemDetailsContext? written;

    public GlobalExceptionHandlerTests() =>
        problemDetailsService.TryWriteAsync(Arg.Do<ProblemDetailsContext>(context => written = context)).Returns(true);

    private async Task<(int Status, ProblemDetails Problem)> Handle(Exception exception)
    {
        var httpContext = new DefaultHttpContext();
        var handler = new GlobalExceptionHandler(problemDetailsService, NullLogger<GlobalExceptionHandler>.Instance);

        Assert.True(await handler.TryHandleAsync(httpContext, exception, CancellationToken.None));

        return (httpContext.Response.StatusCode, written!.ProblemDetails);
    }

    [Theory]
    [InlineData(ErrorKind.InvalidRequest, 400)]
    [InlineData(ErrorKind.Unauthorized, 401)]
    [InlineData(ErrorKind.Forbidden, 403)]
    [InlineData(ErrorKind.NotFound, 404)]
    [InlineData(ErrorKind.Conflict, 409)]
    [InlineData(ErrorKind.TooManyRequests, 429)]
    public async Task Business_errors_map_to_their_status_with_the_code(ErrorKind kind, int expectedStatus)
    {
        var (status, problem) = await Handle(new AppException("SomeCode", kind));

        Assert.Equal(expectedStatus, status);
        Assert.Equal(expectedStatus, problem.Status);
        Assert.Equal("SomeCode", problem.Extensions["code"]);
    }

    [Fact]
    public async Task Business_details_are_added_next_to_the_code()
    {
        var (_, problem) = await Handle(new AppException("CodeIncorrect", ErrorKind.InvalidRequest,
            new Dictionary<string, object> { ["attemptsLeft"] = 4 }));

        Assert.Equal(4, problem.Extensions["attemptsLeft"]);
    }

    [Fact]
    public async Task Validation_errors_are_400_grouped_by_camel_case_field_with_distinct_rule_codes()
    {
        var exception = new ValidationException(
        [
            new ValidationFailure("Password", "message") { ErrorCode = "PasswordLength" },
            new ValidationFailure("Password", "message") { ErrorCode = "PasswordLength" },
            new ValidationFailure("FullName", "message") { ErrorCode = "FullNameRequired" }
        ]);

        var (status, problem) = await Handle(exception);

        var validation = Assert.IsType<ValidationProblemDetails>(problem);
        Assert.Equal(400, status);
        Assert.Equal("ValidationFailed", problem.Extensions["code"]);
        Assert.Equal(["PasswordLength"], validation.Errors["password"]);
        Assert.Equal(["FullNameRequired"], validation.Errors["fullName"]);
        Assert.DoesNotContain(validation.Errors.Values.SelectMany(messages => messages), message => message == "message");
    }

    [Fact]
    public async Task An_unreadable_body_is_400_InvalidRequestBody()
    {
        var (status, problem) = await Handle(new BadHttpRequestException("bad json", 400));

        Assert.Equal(400, status);
        Assert.Equal("InvalidRequestBody", problem.Extensions["code"]);
        Assert.DoesNotContain("bad json", problem.Title + problem.Detail);
    }

    [Fact]
    public async Task An_unexpected_error_is_500_and_hides_the_message()
    {
        var (status, problem) = await Handle(new InvalidOperationException("Connection string Server=secret"));

        Assert.Equal(500, status);
        Assert.Equal("UnexpectedError", problem.Extensions["code"]);
        Assert.DoesNotContain("secret", problem.Title + problem.Detail);
    }
}
