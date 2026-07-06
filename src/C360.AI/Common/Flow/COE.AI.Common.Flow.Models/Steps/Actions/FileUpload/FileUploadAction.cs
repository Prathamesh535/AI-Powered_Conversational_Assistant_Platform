using System.Collections.Generic;

namespace COE.AI.Flow.Models.Steps.Actions.FileUpload
{
    public class FileUploadAction : StepAction, IStepAction<FileUploadConfiguration>
    {
        public FileUploadAction() : base(StepActionType.FileUpload)
        {
            this.Configuration = new FileUploadConfiguration();
        }

        public FileUploadConfiguration Configuration { get; set; }


        public override void Reset()
        {
            // Nullify the result
            this.Result = null;

            // Reset the entity params
            this.Configuration.FileUploadTarget = new FileUploadTarget();
            this.Configuration?.FilesToUpload?.Clear();
            this.Status = StepActionStatus.NotStarted;
        }
    }
}
