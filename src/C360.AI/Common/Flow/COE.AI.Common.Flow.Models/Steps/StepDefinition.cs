using COE.AI.Flow.Models.Fields;
using COE.AI.Flow.Models.Steps.Actions;
using COE.AI.Flow.Models.Steps.Results;
using System.Collections.Generic;

namespace COE.AI.Flow.Models.Steps
{
    public class StepDefinition : IStepBase
    {
        public StepDefinition()
        {
            this.CompletionConfiguration = new StepCompletionConfiguration();
            this.SkipConfiguration = new StepSkipConfiguration();
            this.DataMaps = new List<StepDataMap>();
            this.DataSchema = new List<FieldDefinition>();
            this.NextStepConfiguration = new List<NextStepConfiguration>();
        }

        public string Id { get; set; }

        public List<NextStepConfiguration> NextStepConfiguration { get; set; }

        public StepType Type { get; set; }

        public IStepResult Result { get; set; }

        public List<StepDataMap> DataMaps { get; set; } 

        public List<FieldDefinition> DataSchema { get; set; }

        public StepSkipConfiguration SkipConfiguration { get; set; }

        public StepCompletionConfiguration CompletionConfiguration { get; set; }

        public IStepAction Action { get; set; } 
    }
}
