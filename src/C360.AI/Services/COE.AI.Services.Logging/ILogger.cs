using COE.AI.Common.Models;
using System;
using System.Collections.Generic;

namespace COE.AI.Services.Logging
{
    public interface ILogger
    {
        /// <summary>
        /// Logs events to application insights logs
        /// </summary>
        /// <param name="eventName"></param>
        /// <param name="eventData"></param>
        /// <param name="message"></param>
        void LogEvent(string eventName, Dictionary<string, string> eventData, string message);

        /// <summary>
        /// Logs the FAQ service responses and Language Service responses to application insights
        /// </summary>
        /// <param name="message"></param>
        /// <param name="eventData"></param>
        /// <param name="logLevel"></param>
        void LogTrace(string message, Dictionary<string, string> eventData, LogLevel logLevel = LogLevel.Information);


        /// <summary>
        /// Logs all the exceptions that occurs in bot into application insights
        /// </summary>
        /// <param name="exception"></param>
        /// <param name="eventData"></param>
        /// <param name="message"></param>
        void LogError(Exception exception, Dictionary<string, string> eventData, string message);
    }
}
