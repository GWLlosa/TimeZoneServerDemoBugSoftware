# Quick Start Guide - Dynatrace Error Detection Demo

## Rapid Setup (3 Minutes)

### 1. Extract and Build
```bash
# Extract ZIP file
unzip TimezoneDemo.zip
cd TimezoneDemo

# Restore dependencies
dotnet restore

# Build project
dotnet build
```

### 2. Test Normal Operation
```bash
# Run with valid timezone (PST)
dotnet run

# Open browser to: http://localhost:5000
# You should see the current time displayed

# Test health endpoint
curl http://localhost:5000/health
# Should return HTTP 200 with JSON status
```

### 3. Trigger Error for Dynatrace Testing

**Option A: Use Error Test Configuration**
```bash
# Copy the error configuration
cp appsettings.ErrorTest.json appsettings.json

# Try to run - application will fail to start
dotnet run

# Expected: Application fails with InvalidTimeZoneConfigurationException
# Check logs/ directory for detailed JSON logs
```

**Option B: Manual Configuration**
```bash
# Edit appsettings.json
nano appsettings.json

# Change timezone to any invalid value:
{
  "TimeZoneSettings": {
    "TimeZoneAbbreviation": "XYZ"
  }
}

# Save and run
dotnet run

# Expected: Application fails with detailed error in logs
```

**Option C: Use Development Environment**
```bash
# The Development config already has invalid timezone
dotnet run --environment Development

# Expected: Immediate startup failure
```

## What to Monitor in Dynatrace

1. **Startup Failures**: Application fails to start with invalid timezone
2. **HTTP 500 Errors**: When runtime errors occur
3. **Exception Details**: Check logs/application-*.json for full stack traces
4. **Request Logging**: Every HTTP request logged with timing
5. **Configuration Issues**: Root cause is in TimeZoneSettings

## Valid Timezone Examples
Change appsettings.json to any of these for normal operation:
- "PST" (Pacific Standard Time)
- "EST" (Eastern Standard Time)
- "GMT" (Greenwich Mean Time)
- "UTC" (Coordinated Universal Time)
- "CST" (Central Standard Time)
- "JST" (Japan Standard Time)

## Log Files
All logs written to: `logs/application-YYYYMMDD.json`

Format: Structured JSON with full context

## Troubleshooting

**Application won't start even with valid timezone?**
- Verify .NET 8.0 SDK is installed: `dotnet --version`
- Check logs directory for errors

**Can't find logs?**
- They're created in `logs/` subdirectory after first run
- Check file permissions

**Port conflict?**
- Edit Properties/launchSettings.json
- Or use: `dotnet run --urls "http://localhost:6000"`

## Support
See README.md for complete documentation.
