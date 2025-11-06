using Microsoft.AspNetCore.Mvc;

namespace TimezoneDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly ILogger<HealthController> _logger;

        public HealthController(ILogger<HealthController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Health check endpoint - returns 200 OK as long as the application is running
        /// </summary>
        [HttpGet]
        public IActionResult Get()
        {
            _logger.LogInformation("Health check requested from {ClientIP}", 
                HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown");

            return Ok(new
            {
                status = "healthy",
                timestamp = DateTime.UtcNow,
                application = "TimezoneDemo",
                machineName = Environment.MachineName,
                uptime = Environment.TickCount64 / 1000.0 // seconds
            });
        }
    }
}
