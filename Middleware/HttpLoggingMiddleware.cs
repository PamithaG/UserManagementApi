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
            // 1. Log the incoming request
            context.Request.EnableBuffering(); // Allows reading the body stream multiple times
            
            var requestBody = await ReadStreamAsync(context.Request.Body);
            context.Request.Body.Position = 0; // Reset position so model binders can still read it

            _logger.LogInformation("HTTP Request Received | Method: {Method} | Path: {Path}{Query} | Body: {Body}",
                context.Request.Method,
                context.Request.Path,
                context.Request.QueryString,
                string.IsNullOrWhiteSpace(requestBody) ? "[Empty]" : requestBody);

            // 2. Intercept the outgoing response stream
            var originalResponseBodyStream = context.Response.Body;
            using var responseBodyMemoryStream = new MemoryStream();
            context.Response.Body = responseBodyMemoryStream;

            // Continue executing down the middleware pipeline (Controllers, Exception Handlers, etc.)
            await _next(context);

            // 3. Log the outgoing response
            context.Response.Body.Position = 0;
            var responseBody = await new StreamReader(context.Response.Body).ReadToEndAsync();
            context.Response.Body.Position = 0; // Reset position so the framework can stream it out

            _logger.LogInformation("HTTP Response Sent | Status: {StatusCode} | Path: {Path} | Body: {Body}",
                context.Response.StatusCode,
                context.Request.Path,
                string.IsNullOrWhiteSpace(responseBody) ? "[Empty]" : responseBody);

            // 4. Copy the intercepted stream data back into the true server response stream
            await responseBodyMemoryStream.CopyToAsync(originalResponseBodyStream);
        }

        private static async Task<string> ReadStreamAsync(Stream stream)
        {
            using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
            return await reader.ReadToEndAsync();
        }
    }
}
