using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Flow.Models.Steps.Results.Interruption
{
    public class InterruptionResult : IStepResult
    {
        public StepResultType Type => StepResultType.Interruption;

        public Reply? Reply { get; set; }

        public object? Value { get; set; } = null;

        public bool IsUserInputRequired { get; set; } = false;
    }
}
