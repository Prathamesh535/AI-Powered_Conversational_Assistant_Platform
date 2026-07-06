using COE.AI.Flow.Models.Fields;
using COE.AI.Flow.Models.Steps;
using COE.AI.Common.Models.Infra.Persistence;
using System.Collections.Generic;

namespace COE.AI.Flow.Models
{
    public class ConversationFlowDefinition : IConversationFlowBase, IBasePersistable
    {
        public ConversationFlowDefinition()
        {
            this.StepDefinitions = new List<StepDefinition>();
            this.DataSchema = new List<FieldDefinition>();
        }

        public string? Id { get; set; }

        public ConversationFlowTriggerType TriggerType { get; set; }

        public string? FirstStepId { get; set; }

        public List<StepDefinition> StepDefinitions { get; set; }

        public List<FieldDefinition> DataSchema { get; set; }

        public bool IsResumptionEnabled { get; set; } = true;

        public string Type => nameof(ConversationFlowDefinition);
    }
}
