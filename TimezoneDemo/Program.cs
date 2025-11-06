using Serilog;
using Serilog.Formatting.Compact;
using TimezoneDemo.Middleware;
using TimezoneDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog for structured JSON logging
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("ApplicationName", "TimezoneDemo")
    .Enrich.WithProperty("Environment", builder.Environment.EnvironmentName)
//    .Enrich.WithMachineName()
    .WriteTo.Console()
    .WriteTo.File(
        new CompactJsonFormatter(),
        "logs/application-.json",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        buffered: false)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllersWithViews();

// Register TimeZoneService as Singleton - this will validate timezone on startup
// If timezone is invalid, application will fail to start with exception
builder.Services.AddSingleton<ITimeZoneService, TimeZoneService>();

var app = builder.Build();

// Force initialization of TimeZoneService to validate configuration on startup
// This is the DELIBERATE FLAW - if timezone is invalid, application will fail here
try
{
    var timeZoneService = app.Services.GetRequiredService<ITimeZoneService>();
    Log.Information("Application started successfully with timezone: {TimeZone}", 
        timeZoneService.GetConfiguredTimeZone());
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application failed to start due to configuration error");
    throw; // Re-throw to prevent application from starting with invalid config
}

// Configure the HTTP request pipeline
app.UseSerilogRequestLogging();

// Custom middleware for request logging (detailed JSON logs)
app.UseMiddleware<RequestLoggingMiddleware>();

// Custom middleware for error handling (catches exceptions and returns 500)
app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

try
{
    Log.Information("Starting web application on {MachineName}", Environment.MachineName);
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
