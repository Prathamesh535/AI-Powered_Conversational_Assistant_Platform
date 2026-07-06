using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps;

namespace COE.AI.Flow.Models
{
    public class IntentLookupResult
    {
        public IntentLookupResult()
        {
            this.ConversationFlowDefinition = new ConversationFlowDefinition();
        }

        public StepDefinition? StepDefinition { get; set; }

        public ConversationFlowDefinition ConversationFlowDefinition { get; set; }
    }
}