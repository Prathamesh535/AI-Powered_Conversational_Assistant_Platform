namespace COE.AI.Flow.Models.Steps.Results.Boolean
{
    public class BooleanResult : IStepResult
    {
        public StepResultType Type => StepResultType.Boolean;

        public Reply? Reply { get; set; }

        public object? Value { get; set; } = null;

        public bool IsUserInputRequired { get; set; } = true;
    }
}
