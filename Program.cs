using SecureLoggingDemo.Middleware;
using SecureLoggingDemo.Logging;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .Enrich.With<PasswordRedactorEnricher>()
    .WriteTo.Console()
    .WriteTo.File("app-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Add Serilog as the logging provider
builder.Host.UseSerilog();

// Add MVC / controller services
builder.Services.AddControllers();

// Console + file logging
//builder.Logging.ClearProviders();
//builder.Logging.AddConsole();

// Serilog.Extensions.Logging.File => Designed to simplify file logging in ASP.NET Core app by
// integrating Serilog's robustfile logging capabilitioes with Microsoft's ILoggerFactory abstraction.
//builder.Logging.AddFile("app.log");

var app = builder.Build();

// Minimal error-handling middle: catch exceptions and return safe.
app.UseMiddleware<ErrorHandlingMiddleware>();

// Map attribute-routed controllers (enables /login)
app.MapControllers();

app.Run();