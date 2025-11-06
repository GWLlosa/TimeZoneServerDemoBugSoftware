namespace TimezoneDemo.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var requestStartTime = DateTime.UtcNow;

            // Log request details
            _logger.LogInformation(
                "HTTP Request: {Method} {Path} {QueryString} - Client IP: {ClientIP}, User Agent: {UserAgent}",
                context.Request.Method,
                context.Request.Path,
                context.Request.QueryString,
                context.Connection.RemoteIpAddress?.ToString() ?? "Unknown",
                context.Request.Headers["User-Agent"].ToString());

            // Call the next middleware
            await _next(context);

            var requestDuration = DateTime.UtcNow - requestStartTime;

            // Log response details
            _logger.LogInformation(
                "HTTP Response: {Method} {Path} - Status: {StatusCode}, Duration: {Duration}ms",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                requestDuration.TotalMilliseconds);
        }
    }
}
