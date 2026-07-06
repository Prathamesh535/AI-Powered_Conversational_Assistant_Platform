namespace COE.AI.Flow.Models.Steps.Results.FileUpload
{
    public class FileUploadResult : IStepResult
    {
        public StepResultType Type => StepResultType.FileUpload;

        public Reply? Reply { get; set; }

        public object? Value { get; set; } = null;

        public bool IsUserInputRequired { get; set; } = true;
    }
}
