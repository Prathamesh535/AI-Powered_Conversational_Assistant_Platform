namespace COE.AI.Flow.Models.Steps.Actions
{
    public class ActionExecutionResult
    {
        public object? Data { get; set; }

        public object? Error { get; set; }

        public StepActionStatus Status { get; set; }
    }
}
