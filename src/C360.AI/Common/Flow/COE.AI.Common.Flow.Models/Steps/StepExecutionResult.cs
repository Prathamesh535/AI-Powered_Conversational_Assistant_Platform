using System;

namespace COE.AI.Flow.Models.Steps
{
    public class StepExecutionResult
    {
        public Step? ExecutedStep { get; set; } = new Step();

        /// <summary>
        /// The completion condition that was violated. The reply 
        /// associated with condition will be shown to the user.
        /// </summary>
        public StepCompletionConfiguration? ViolatedCondition { get; set; }

        public Exception? ExecutionException { get; set; }
    }
}
