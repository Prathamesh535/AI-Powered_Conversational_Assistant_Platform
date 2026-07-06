namespace COE.AI.Flow.Models.Steps.Results.DateTime
{
    public class DateTimeResult : IStepResult
    {
        public StepResultType Type => StepResultType.DateTime;

        public Reply? Reply { get; set; }

        public object? Value { get; set; } = null;

        public bool IsUserInputRequired { get; set; } = true;
    }
}
