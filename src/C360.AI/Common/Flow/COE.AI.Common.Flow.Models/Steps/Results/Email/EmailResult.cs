namespace COE.AI.Flow.Models.Steps.Results.Email
{
    public class EmailResult : IStepResult
    {
        public StepResultType Type => StepResultType.Email;

        public Reply? Reply { get; set; }

        public object? Value { get; set; }

        public bool IsUserInputRequired { get; set; } = true;
    }
}
