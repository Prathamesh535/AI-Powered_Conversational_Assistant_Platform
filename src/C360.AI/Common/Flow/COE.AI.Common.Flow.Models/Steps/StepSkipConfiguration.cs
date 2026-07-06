using System.Collections.Generic;

namespace COE.AI.Flow.Models.Steps
{
    public class StepSkipConfiguration
    {
        public StepSkipConfiguration()
        {
            this.Conditions = new List<StepFieldCondition>();
        }

        public ConditionEvaluationType EvaluationType { get; set; }

        public List<StepFieldCondition> Conditions { get; set; }
    }
}
