using COE.AI.Common.Models;
using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Logging;
using COE.AI.Infra.Contracts.Caching;
using COE.AI.Services.Logging;
using System;

namespace COE.AI.Flow.Core
{
    public class BaseFlowService
    {
        private ILogger Logger { get; set; }

        private ICacheProvider CacheProvider { get; set; }

        public BaseFlowService(ILogger logger, ICacheProvider cacheProvider)
        {
            this.Logger = logger;
            this.CacheProvider = cacheProvider;
        }

        protected void LogFlowError(string logSource, string conversationId, Exception exception, ConversationFlow? flow, string? stepId, string? userId, object? stepInput, object? initialData)
        {
            var logItem = new FlowErrorLogItem
            {
                ConversationId = conversationId,
                ConversationFlowId = flow?.Id ?? string.Empty,
                StepId = stepId,
                LogSource = logSource,
                UserId = userId,
                StepInput = stepInput,
                InitialData = initialData,
                Exception = exception,
                ExceptionMessage = exception?.Message,
            };

            // If an exception occurs,

            if (flow != null)
            {
                // 1. Cache the current version of the flow with a en error prefix.
                this.CacheProvider.AddOrUpdate($"Error:ConversationFlow:{conversationId}", () => flow, TimeSpan.FromDays(15));
            }

            // 2. Log the exception details.
            this.Logger.LogTrace($"FlowException:{conversationId}:{logSource}", logItem.GetPropDictionary(), LogLevel.Error);
        }
    }
}
