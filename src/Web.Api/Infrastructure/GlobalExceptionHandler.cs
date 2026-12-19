
namespace Web.Api.Infrastructure;

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Localization;

internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        Action<ILogger, Exception?> log = LoggerMessage.Define(
            LogLevel.Error, new EventId(1099, "Logs.UnhandledException"),
            Messages.Get("Logs.UnhandledException", "Unhandled exception occurred"));
        log(logger, exception);

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1",
            Title = Messages.Get("Errors.ServerFailure", "Server failure"),
            Detail = Messages.Get("Errors.Unexpected", "An unexpected error occurred")
        };

        httpContext.Response.StatusCode = problemDetails.Status.Value;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}

