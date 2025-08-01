using Serilog.Core;
using Serilog.Events;

namespace SecureLoggingDemo.Logging;

public class PasswordRedactorEnricher : ILogEventEnricher
{
    private static readonly string[] SensitiveKeys = { "Password", "password" };

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        foreach (var key in SensitiveKeys)
        {
            if (logEvent.Properties.ContainsKey(key))
            {
                logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty(key, "[REDACTED]"));
            }
        }
    }
}