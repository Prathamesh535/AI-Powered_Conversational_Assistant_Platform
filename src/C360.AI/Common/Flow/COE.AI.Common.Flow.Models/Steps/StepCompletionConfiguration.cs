using System.Collections.Generic;

namespace COE.AI.Flow.Models.Steps
{
    public class StepCompletionConfiguration
    {
        public StepCompletionConfiguration()
        {
            this.Conditions = new List<StepFieldCondition>();
            this.StatusOnComplete = StepExecutionStatus.Completed;
        }

        public List<StepFieldCondition> Conditions { get; set; }

        public StepExecutionStatus StatusOnIncomplete { get; set; }

        public StepExecutionStatus StatusOnComplete { get; set; }

        public ConditionEvaluationType EvaluationType { get; set; }
    }
}
