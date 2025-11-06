namespace TimezoneDemo.Exceptions
{
    /// <summary>
    /// Exception thrown when an invalid timezone abbreviation is configured
    /// </summary>
    public class InvalidTimeZoneConfigurationException : Exception
    {
        public string ConfiguredTimeZone { get; }
        
        public InvalidTimeZoneConfigurationException(string configuredTimeZone)
            : base($"Invalid timezone abbreviation '{configuredTimeZone}' configured in appsettings.json. " +
                   $"Please use a valid timezone abbreviation from the Wikipedia list of time zone abbreviations.")
        {
            ConfiguredTimeZone = configuredTimeZone;
        }

        public InvalidTimeZoneConfigurationException(string configuredTimeZone, Exception innerException)
            : base($"Invalid timezone abbreviation '{configuredTimeZone}' configured in appsettings.json. " +
                   $"Please use a valid timezone abbreviation from the Wikipedia list of time zone abbreviations.", 
                   innerException)
        {
            ConfiguredTimeZone = configuredTimeZone;
        }
    }
}
