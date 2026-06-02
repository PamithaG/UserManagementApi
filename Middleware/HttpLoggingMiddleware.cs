using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace UserManagementApi.Middleware
{
    public class HttpLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<HttpLoggingMiddleware> _logger;

        public HttpLoggingMiddleware(RequestDelegate next, ILogger<HttpLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Log the incoming request safely
            context.Request.EnableBuffering();
            var requestBody = await ReadStreamAsync(context.Request.Body);
            context.Request.Body.Position = 0;

            _logger.LogInformation("HTTP Request Received | Method: {Method} | Path: {Path}{Query} | Body: {Body}",
                context.Request.Method,
                context.Request.Path,
                context.Request.QueryString,
                string.IsNullOrWhiteSpace(requestBody) ? "[Empty]" : requestBody);

            // Intercept the response stream WITHOUT a restrictive nested 'using' wrapper
            var originalResponseBodyStream = context.Response.Body;
            using var responseBodyMemoryStream = new MemoryStream();
            context.Response.Body = responseBodyMemoryStream;

            try
            {
                // Continue down the execution pipeline (will hit ExceptionHandlingMiddleware if it crashes)
                await _next(context);
            }
            finally
            {
                // Log the outgoing response (even if an error payload was written to it)
                responseBodyMemoryStream.Position = 0;
                var responseBody = await new StreamReader(responseBodyMemoryStream, Encoding.UTF8, false, 1024, leaveOpen: true).ReadToEndAsync();
                
                _logger.LogInformation("HTTP Response Sent | Status: {StatusCode} | Path: {Path} | Body: {Body}",
                    context.Response.StatusCode,
                    context.Request.Path,
                    string.IsNullOrWhiteSpace(responseBody) ? "[Empty]" : responseBody);

                // Safely push the data back up to the true client stream
                responseBodyMemoryStream.Position = 0;
                await responseBodyMemoryStream.CopyToAsync(originalResponseBodyStream);
                
                // Restore the original stream reference so ASP.NET Core can clean up naturally
                context.Response.Body = originalResponseBodyStream;
            }
        }

        private static async Task<string> ReadStreamAsync(Stream stream)
        {
            using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
            return await reader.ReadToEndAsync();
        }
    }
}
