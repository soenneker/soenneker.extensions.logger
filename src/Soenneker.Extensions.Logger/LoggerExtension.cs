using System;
using Microsoft.Extensions.Logging;
using Soenneker.Extensions.DateTimeOffsets;

namespace Soenneker.Extensions.Logger;

/// <summary>
/// A collection of helpful ILogger extension methods
/// </summary>
public static class LoggerExtension
{
    private static readonly Action<ILogger, string, string, Exception?> _logTime =
        LoggerMessage.Define<string, string>(LogLevel.Debug, default, "Current time: {time} ({timeZoneId})",
            new LogDefineOptions { SkipEnabledCheck = true });

    /// <summary>
    /// Logs startup information, including the current time in the specified time zone, using the provided logger.
    /// </summary>
    /// <param name="logger">The logger instance used to write the startup information messages. Cannot be null.</param>
    /// <param name="timeZoneInfo">The time zone to use when formatting the current time in the log output. Cannot be null.</param>
    public static void LogStartupInformation(this ILogger logger, TimeZoneInfo timeZoneInfo)
    {
        if (!logger.IsEnabled(LogLevel.Debug))
            return;

        logger.LogDebug("----- Startup information -----");

        _logTime(logger, DateTimeOffset.UtcNow.ToTz(timeZoneInfo).ToPreciseFormat(), timeZoneInfo.Id, null);

        logger.LogDebug("----- /Startup information -----");
    }
}
