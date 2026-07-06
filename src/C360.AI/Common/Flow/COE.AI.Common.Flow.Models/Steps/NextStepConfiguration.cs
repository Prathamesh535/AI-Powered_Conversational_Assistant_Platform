using COE.AI.Flow.Models.Steps;

namespace COE.AI.Flow.Models.Steps
{
    public class NextStepConfiguration
    {
        public string NextStepDefinitionId { get; set; }

        public StepFieldCondition Condition { get; set; }

        public bool BypassCondition { get; set; } 

        public bool ResetStep { get; set; }
    }
}
