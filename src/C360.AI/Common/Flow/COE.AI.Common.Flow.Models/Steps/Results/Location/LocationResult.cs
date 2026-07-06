namespace COE.AI.Flow.Models.Steps.Results.Location
{
    public class LocationResult : IStepResult
    {
        public StepResultType Type => StepResultType.LocationSelect;

        public Reply? Reply { get; set; }

        public object? Value { get; set; } 

        public bool IsUserInputRequired { get; set; } = true;
    }
}
