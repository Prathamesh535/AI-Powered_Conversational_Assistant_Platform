using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps.Actions;

namespace COE.AI.Flow.Models.Steps.Actions.TemplateGeneration
{
    public class TemplateGenerationAction : StepAction, IStepAction<TemplateGenerationActionConfiguration>
    {
        public TemplateGenerationAction() : base(StepActionType.TemplateGeneration)
        {
            this.Configuration = new TemplateGenerationActionConfiguration();
        }

        public TemplateGenerationActionConfiguration Configuration { get; set; }

        public override void Reset()
        {
            this.Result = null;
            this.Status = StepActionStatus.NotStarted;
        }
    }
}
