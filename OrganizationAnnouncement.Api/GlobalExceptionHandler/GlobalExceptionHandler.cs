
using Microsoft.AspNetCore.Diagnostics;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Domain.Common.Exceptions;

namespace OrganizationAnnouncement.Api.ExceptionHandling;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        int statusCode;
        string message;

        if (exception is BaseException baseException)
        {
            statusCode = baseException.StatusCode;
            message = baseException.Message;
        }
        else if (exception is DomainException domainException)
        {
            statusCode = StatusCodes.Status409Conflict;
            message = domainException.Message;

            _logger.LogWarning(
                domainException,
                "Domain rule violation");
        }
        else
        {
            statusCode = StatusCodes.Status500InternalServerError;
            message = "An unexpected error occurred.";

            _logger.LogError(
                exception,
                "An unexpected error occurred");
        }

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            new { message },
            cancellationToken);

        return true;
    }
}
