using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace UserManagementApi.Middleware;
public class BadRequestBodyExceptionHandler : IExceptionHandler
{
    private readonly ILogger<BadRequestBodyExceptionHandler> _logger;

    public BadRequestBodyExceptionHandler(ILogger<BadRequestBodyExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // Check if the exception represents an invalid/malformed request body
        if (exception is BadHttpRequestException || exception is JsonException)
        {
            _logger.LogWarning(exception, "A malformed or missing request body was submitted.");

            // Configure standard ProblemDetails for client consumption
            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid Request Body",
                Detail = "The provided request body is malformed, missing, or could not be parsed.",
                Instance = httpContext.Request.Path
            };

            // Set response properties
            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            httpContext.Response.ContentType = "application/problem+json";

            // Write the error output out to the network stream
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            // Return true to signal that this exception has been successfully handled
            return true;
        }

        // Return false to pass any other unexpected exceptions down the pipeline (e.g. 500 Server Errors)
        return false;
    }
}
