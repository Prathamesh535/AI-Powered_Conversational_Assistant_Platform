using COE.AI.Common.Models;
using COE.AI.Services.Logging;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;
using System;
using System.Collections.Generic;

namespace C360.AI.Infra.Logging.ApplicationInsights
{
    public class AppInsightsLogger : ILogger
    {
        readonly TelemetryClient telemetryClient;

        public AppInsightsLogger(TelemetryClient telemetryClient)
        {
            this.telemetryClient = telemetryClient;
        }

        public void LogError(Exception exception, Dictionary<string, string> eventData, string message)
        {
            this.telemetryClient.TrackException(exception, eventData);
        }

        public void LogEvent(string eventName, Dictionary<string, string> eventData, string message)
        {
            this.telemetryClient.TrackEvent(eventName, eventData);
        }

        public void LogTrace(string message, Dictionary<string, string> eventData, LogLevel logLevel = LogLevel.Information)
        {
            this.telemetryClient.TrackTrace(message, (SeverityLevel) logLevel, eventData);
        }
    }
}
