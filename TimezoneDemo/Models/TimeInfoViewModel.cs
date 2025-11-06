namespace TimezoneDemo.Models
{
    public class TimeInfoViewModel
    {
        public DateTime CurrentDateTime { get; set; }
        public string FormattedDateTime { get; set; } = string.Empty;
        public string TimeZoneAbbreviation { get; set; } = string.Empty;
        public string MachineName { get; set; } = string.Empty;
        public DateTime RequestTime { get; set; }
    }
}
