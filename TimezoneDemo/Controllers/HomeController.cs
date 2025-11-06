using Microsoft.AspNetCore.Mvc;
using TimezoneDemo.Services;
using TimezoneDemo.Models;

namespace TimezoneDemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITimeZoneService _timeZoneService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ITimeZoneService timeZoneService, ILogger<HomeController> logger)
        {
            _timeZoneService = timeZoneService;
            _logger = logger;
        }

        public IActionResult Index()
        {
            _logger.LogInformation("Index page requested");

            var model = new TimeInfoViewModel
            {
                CurrentDateTime = _timeZoneService.GetCurrentDateTime(),
                FormattedDateTime = _timeZoneService.GetFormattedDateTime(),
                TimeZoneAbbreviation = _timeZoneService.GetConfiguredTimeZone(),
                MachineName = Environment.MachineName,
                RequestTime = DateTime.UtcNow
            };

            _logger.LogInformation(
                "Serving time information - TimeZone: {TimeZone}, DateTime: {DateTime}",
                model.TimeZoneAbbreviation,
                model.FormattedDateTime);

            return View(model);
        }
    }
}
