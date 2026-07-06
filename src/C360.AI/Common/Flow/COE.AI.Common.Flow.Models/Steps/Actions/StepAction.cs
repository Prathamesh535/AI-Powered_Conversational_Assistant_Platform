namespace COE.AI.Flow.Models.Steps.Actions
{
    public abstract class StepAction : IStepAction
    {
        public StepAction(StepActionType stepActionType)
        {
            this.Type = stepActionType;
        }

        public StepActionType Type { get; set; }

        public object? Result { get; set; }

        public StepActionStatus Status { get; set; }

        public bool ShouldExecuteInBackground { get; set; } = false;

        public abstract void Reset();
    }
}
