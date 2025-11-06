using System.Text.Json;
using TimezoneDemo.Exceptions;

namespace TimezoneDemo.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Log the full exception details with structured logging
            _logger.LogError(exception, 
                "Unhandled exception occurred. Request Path: {Path}, Method: {Method}, TimeZoneError: {IsTimeZoneError}",
                context.Request.Path,
                context.Request.Method,
                exception is InvalidTimeZoneConfigurationException);

            // Set response status to 500
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "text/html";

            // Return generic error page WITHOUT exposing exception details
            var errorHtml = @"
<!DOCTYPE html>
<html>
<head>
    <title>Internal Server Error</title>
    <style>
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f5f5f5;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
            margin: 0;
        }
        .error-container {
            background: white;
            padding: 40px;
            border-radius: 8px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            text-align: center;
            max-width: 500px;
        }
        h1 {
            color: #d32f2f;
            font-size: 48px;
            margin: 0 0 20px 0;
        }
        p {
            color: #666;
            font-size: 18px;
            line-height: 1.6;
        }
    </style>
</head>
<body>
    <div class='error-container'>
        <h1>500</h1>
        <h2>Internal Server Error</h2>
        <p>An internal server error occurred while processing your request.</p>
        <p>The error has been logged and will be investigated.</p>
    </div>
</body>
</html>";

            await context.Response.WriteAsync(errorHtml);
        }
    }
}
