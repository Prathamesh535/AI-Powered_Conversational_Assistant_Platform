using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Flow.Models.Steps.Results.Termination
{
    public class TerminationResult : IStepResult
    {
        public StepResultType Type => StepResultType.Termination;

        public object? Value { get; set; } = null;

        public bool IsUserInputRequired { get; set; } = false;
    }
}
