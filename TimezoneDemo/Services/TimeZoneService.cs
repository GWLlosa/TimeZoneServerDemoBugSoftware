using TimezoneDemo.Exceptions;

namespace TimezoneDemo.Services
{
    public interface ITimeZoneService
    {
        string GetConfiguredTimeZone();
        DateTime GetCurrentDateTime();
        string GetFormattedDateTime();
    }

    public class TimeZoneService : ITimeZoneService
    {
        private readonly string _configuredTimeZone;
        private readonly ILogger<TimeZoneService> _logger;

        public TimeZoneService(IConfiguration configuration, ILogger<TimeZoneService> logger)
        {
            _logger = logger;
            _configuredTimeZone = configuration["TimeZoneSettings:TimeZoneAbbreviation"] 
                ?? throw new InvalidTimeZoneConfigurationException("NULL");

            _logger.LogInformation("Validating configured timezone: {TimeZone}", _configuredTimeZone);

            // DELIBERATE FLAW: Validate the timezone and throw exception if invalid
            if (!ValidTimeZones.IsValid(_configuredTimeZone))
            {
                _logger.LogError("Invalid timezone configuration detected: {TimeZone}", _configuredTimeZone);
                throw new InvalidTimeZoneConfigurationException(_configuredTimeZone);
            }

            _logger.LogInformation("Timezone validation successful: {TimeZone}", _configuredTimeZone);
        }

        public string GetConfiguredTimeZone()
        {
            return _configuredTimeZone;
        }

        public DateTime GetCurrentDateTime()
        {
            // Using robust, standard .NET mechanisms for getting current time
            return DateTime.Now;
        }

        public string GetFormattedDateTime()
        {
            var now = GetCurrentDateTime();
            return now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        }
    }
}
