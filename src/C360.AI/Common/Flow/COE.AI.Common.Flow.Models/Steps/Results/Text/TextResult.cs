namespace COE.AI.Flow.Models.Steps.Results.Text
{
    public class TextResult : IStepResult
    {
        public StepResultType Type { get => StepResultType.Text; }

        public Reply? Reply { get; set; }

        public object? Value { get; set; } = null;

        public bool IsUserInputRequired { get; set; }
    }
}
