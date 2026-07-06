using COE.AI.Flow.Models.Steps;
using System;

namespace COE.AI.Flow.Models
{
    public class ConversationResult
    {
        public bool IsLastExecutionSuccessful { get; set; }

        public bool IsTerminated { get; set; }

        public string? ConversationId { get; set; }

        public StepExecutionResult? StepResult { get; set; }

        public Exception? ExecutionException { get; set; }
    }
}
