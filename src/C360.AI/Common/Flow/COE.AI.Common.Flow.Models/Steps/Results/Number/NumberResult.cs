namespace COE.AI.Flow.Models.Steps.Results.Number
{
    public class NumberResult : IStepResult
    {
        public StepResultType Type => StepResultType.Number;

        public Reply? Reply { get; set; }

        public object? Value { get; set; } = null;

        public bool IsUserInputRequired { get; set; } = true;
    }
}
