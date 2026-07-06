namespace COE.AI.Flow.Models.Steps.Results.None
{
    /// <summary>
    /// This represents the None result, which means the step doesn't expect any input from the user.
    /// This result is used for doing data mapping operations, step actions, etc., without sending
    /// anything to the user. Not to be confused with the None intent.
    /// </summary>
    public class NoneResult : IStepResult
    {
        public StepResultType Type => StepResultType.None;

        public object? Value { get; set; } = null;

        public bool IsUserInputRequired { get; set; } = false;
    }
}
