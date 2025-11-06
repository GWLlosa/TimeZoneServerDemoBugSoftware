# TimezoneDemo - Dynatrace Error Detection Demo Application

## Overview
This ASP.NET Core application displays the current date, time, and timezone. It includes a **deliberate configuration flaw** designed to demonstrate Dynatrace's error detection and root cause analysis capabilities.

## Features
- Displays current date, time, and configured timezone
- Robust time retrieval using standard .NET DateTime mechanisms
- Timezone configuration via appsettings.json
- Structured JSON logging using Serilog
- All HTTP requests logged with detailed information
- Custom error handling that returns HTTP 500 without exposing stack traces
- **/health endpoint** - Returns HTTP 200 with application status as long as server is alive

## The Deliberate Flaw
The application validates the configured timezone against a whitelist of valid timezone abbreviations (based on Wikipedia's list). When an **invalid timezone** is configured:

1. The application throws an `InvalidTimeZoneConfigurationException`
2. The exception propagates up the call stack
3. The error handling middleware catches it and returns HTTP 500
4. Full exception details are logged in JSON format
5. Users see a generic error page (no sensitive information exposed)

## Project Structure
```
TimezoneDemo/
├── Controllers/
│   └── HomeController.cs          # Main controller
├── Models/
│   └── TimeInfoViewModel.cs       # View model for time display
├── Services/
│   ├── TimeZoneService.cs         # Service that validates timezone
│   └── ValidTimeZones.cs          # Whitelist of valid timezone abbreviations
├── Exceptions/
│   └── InvalidTimeZoneConfigurationException.cs  # Custom exception
├── Middleware/
│   ├── RequestLoggingMiddleware.cs   # Logs all requests in JSON
│   └── ErrorHandlingMiddleware.cs    # Catches exceptions, returns 500
├── Views/
│   └── Home/
│       └── Index.cshtml           # Main view
├── appsettings.json               # Configuration (valid timezone)
├── appsettings.Development.json   # Configuration (invalid timezone for testing)
├── Program.cs                     # Application entry point
└── TimezoneDemo.csproj           # Project file
```

## Configuration

### appsettings.json
```json
{
  "TimeZoneSettings": {
    "TimeZoneAbbreviation": "PST"
  }
}
```

### Valid Timezone Abbreviations
The application accepts timezone abbreviations from Wikipedia's list, including:
- **North America**: EST, EDT, CST, CDT, MST, MDT, PST, PDT, AKST, AKDT, HST
- **Europe**: GMT, UTC, WET, WEST, CET, CEST, EET, EEST, BST
- **Asia**: JST, KST, IST, PKT, CST, ICT
- **Australia**: AWST, ACST, AEST, AEDT
- And many more...

See `Services/ValidTimeZones.cs` for the complete list.

## Running the Application

### Prerequisites
- .NET 8.0 SDK or later

### Steps
1. Extract the ZIP file
2. Open terminal in the project directory
3. Run: `dotnet restore`
4. Run: `dotnet run`
5. Open browser to: `https://localhost:5001` or `http://localhost:5000`

### Health Check Endpoint

The application includes a **/health** endpoint for monitoring:

```bash
# Check if application is running
curl http://localhost:5000/health
```

**Response (HTTP 200 OK):**
```json
{
  "status": "healthy",
  "timestamp": "2025-11-03T18:30:45.123Z",
  "application": "TimezoneDemo",
  "machineName": "SERVER01",
  "uptime": 42.5
}
```

This endpoint:
- Always returns HTTP 200 as long as the application is alive
- Useful for load balancers, Kubernetes liveness probes, and monitoring tools
- Provides application metadata and uptime in seconds
- Logged like all other requests

## Testing Dynatrace Error Detection

### Scenario 1: Normal Operation (Valid Timezone)
1. Use `appsettings.json` with a valid timezone (e.g., "PST", "EST", "GMT")
2. Start the application
3. Application starts successfully
4. Access the website - see current time displayed
5. Check logs in `logs/` directory - all requests logged in JSON format

### Scenario 2: Trigger Error (Invalid Timezone)
1. Edit `appsettings.json` and change timezone to an invalid value:
   ```json
   "TimeZoneSettings": {
     "TimeZoneAbbreviation": "INVALID_TZ"
   }
   ```
2. **IMPORTANT**: The application will **fail to start** with this configuration
3. Check the logs to see the startup failure with full exception details

### Scenario 3: Runtime Error (Simulated Reconfiguration)
For a true runtime error demonstration:
1. Start with valid timezone (e.g., "PST")
2. Application runs normally
3. To simulate reconfiguration:
   - Stop the application
   - Change timezone to invalid value in appsettings.json
   - Restart the application
   - Application will fail to start
4. This simulates what happens when configuration is updated incorrectly

### Scenario 4: Using Development Configuration
The project includes `appsettings.Development.json` with an invalid timezone:
```bash
# Run with Development environment
dotnet run --environment Development
```
This will immediately trigger the error on startup.

## Logging

### Log Location
All logs are written to: `logs/application-YYYYMMDD.json`

### Log Format
Structured JSON with the following information:
- Timestamp
- Log level
- Message
- Request details (method, path, IP, user agent)
- Response details (status code, duration)
- Exception details (when errors occur)
- Machine name
- Environment name

### Example Log Entry
```json
{
  "@t": "2025-11-03T10:30:45.1234567Z",
  "@mt": "HTTP Request: {Method} {Path} {QueryString} - Client IP: {ClientIP}",
  "@l": "Information",
  "Method": "GET",
  "Path": "/",
  "QueryString": "",
  "ClientIP": "::1",
  "MachineName": "SERVER01",
  "Environment": "Production"
}
```

## Error Handling

### User Experience
When an error occurs, users see a clean error page:
- HTTP 500 status code
- Generic error message
- No stack traces or sensitive information
- Professional appearance

### Developer/Operations View
The logs contain complete error information:
- Full exception stack trace
- Exception type
- Inner exceptions
- Request context
- Timing information

## Dynatrace Integration Points

This application is designed to demonstrate:

1. **Error Detection**: Dynatrace should detect HTTP 500 errors
2. **Root Cause Analysis**: Exception details in logs help identify the misconfiguration
3. **Service Health**: Startup failures indicate configuration issues
4. **Request Monitoring**: All requests logged with performance metrics
5. **Distributed Tracing**: Can be extended with Dynatrace OneAgent

## Troubleshooting

### Application Won't Start
- Check `appsettings.json` for valid timezone abbreviation
- Review logs in `logs/` directory
- Ensure .NET 8.0 SDK is installed

### Logs Not Appearing
- Check that `logs/` directory has write permissions
- Verify Serilog configuration in Program.cs

### Port Already in Use
- Edit `Properties/launchSettings.json` to change ports
- Or run: `dotnet run --urls "http://localhost:6000"`

## License
This is a demonstration application for Dynatrace testing purposes.
