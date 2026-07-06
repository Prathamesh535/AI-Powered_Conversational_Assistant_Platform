namespace COE.AI.Flow.Models.Steps.Results.Object
{
    public class ObjectResult : IStepResult
    {
        public StepResultType Type => StepResultType.Object;

        public object? Value { get; set; }

        public bool IsUserInputRequired { get; set; } = false;
    }
}
