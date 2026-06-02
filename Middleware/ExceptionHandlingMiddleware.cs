using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace UserManagementApi.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Pass control to the next middleware component in the pipeline
                await _next(context);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "An unhandled exception occurred while processing request {Path}.", context.Request.Path);

                if (ex is BadHttpRequestException || ex is JsonException)
                {
                    _logger.LogWarning(ex, "A malformed or invalid request body was submitted to {Path}.", context.Request.Path);

                    // Handle as a 400 Bad Request
                    await HandleExceptionAsync(
                        context,
                        statusCode: StatusCodes.Status400BadRequest,
                        errorMessage: "The provided request body is malformed, missing, or could not be parsed."
                    );
                }
                else
                {
                    await HandleExceptionAsync(
                        context, 
                        statusCode: StatusCodes.Status500InternalServerError, 
                        errorMessage: "Internal server error."
                    );
                }
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, int statusCode, string errorMessage)
        {
            // Clear any partial response configurations before writing
            context.Response.Clear();
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            // Structure the response payload uniformally
            var responsePayload = new { error = errorMessage };
            var jsonResponse = JsonSerializer.Serialize(responsePayload);
            
            await context.Response.WriteAsync(jsonResponse);
        }
    }
}
