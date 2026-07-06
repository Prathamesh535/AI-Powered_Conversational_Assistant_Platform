using COE.AI.Flow.Models.Steps.Results;
using System;

namespace COE.AI.Flow.Models
{
    public class FlowExecutionResult
    {
        public IStepResult? Result { get; set; }

        public StepType Type { get; set; }

        public bool IsTerminated { get; set; }

        public bool IsSessionExpired { get; set; }

        public bool IsUserInputRequired { get; set; }

        public Exception? ExecutionException { get; set; }

        public bool WasExecutionSuccessful { get; set; }

        public string? ResumptionText { get; set; }
    }
}
