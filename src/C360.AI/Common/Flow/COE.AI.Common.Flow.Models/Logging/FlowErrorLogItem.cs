using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace COE.AI.Flow.Models.Logging
{
    public class FlowErrorLogItem
    {
        public Exception Exception { get; set; }

        public string LogSource { get; set; }

        public string? ConversationId { get; set; }

        public string? ConversationFlowId { get; set; }

        public string? StepId { get; set; }

        public string? UserId { get; set; }

        public object? StepInput { get; set; }

        public object? InitialData { get; set; }

        public string? ExceptionMessage { get; set; }

        public Dictionary<string, string> GetPropDictionary()
        {
            var keyValuePairs = new Dictionary<string, string>();

            foreach (var prop in this.GetType().GetProperties())
            {
                keyValuePairs.Add(prop.Name, JsonConvert.SerializeObject(prop.GetValue(this, null) ?? string.Empty));
            }

            return keyValuePairs;
        }
    }
}
