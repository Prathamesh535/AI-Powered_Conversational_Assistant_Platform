using COE.AI.Flow.Models.Converters;
using COE.AI.Flow.Models.Fields;
using COE.AI.Flow.Models.Steps.Actions;
using COE.AI.Flow.Models.Steps.Results;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace COE.AI.Flow.Models.Steps
{
    public class Step : IStepBase
    {
        public Step()
        {
            this.Id = Guid.NewGuid().ToString("N");
            this.NextStepConfiguration = new List<NextStepConfiguration>();
            this.DataMaps = new List<StepDataMap>();
            this.SkipConfiguration = new StepSkipConfiguration();
            this.CompletionConfiguration = new StepCompletionConfiguration();
            this.IsUserIdRequired = true; // Every step, by default, requires the user ID to be present. If it's not required, the flag should be set at the step level.
            this.Data = new List<Field>();
        }

        public string Id { get; set; }

        public List<NextStepConfiguration> NextStepConfiguration { get; set; }

        public StepType Type { get; set; }

        [JsonConverter(typeof(StepResultConverter))]
        public IStepResult Result { get; set; }

        public List<StepDataMap> DataMaps { get; set; }

        public object? Input { get; set; }

        public List<Field> Data { get; set; }

        public StepSkipConfiguration SkipConfiguration { get; set; }

        public StepCompletionConfiguration CompletionConfiguration { get; set; }

        [JsonConverter(typeof(StepActionConverter))]
        public IStepAction Action { get; set; }

        public StepExecutionStatus ExecutionStatus { get; set; }

        public string DefinitionId { get; set; }

        public bool IsUserIdRequired { get; set; }
    }
}
