using COE.AI.Common.Exceptions.Steps;
using COE.AI.Flow.Models;
using COE.AI.Flow.Contracts.Steps;
using COE.AI.Flow.Steps.ApiRequest.Contracts;
using COE.AI.Flow.Steps.Core.Contracts;
using COE.AI.Flow.Steps.FileUpload.Contracts;
using COE.AI.Flow.Steps.TemplateGeneration.Contracts;

namespace COE.AI.Flow.Steps.Core
{
    public class StepActionFactory : IStepActionFactory
    {
        public ITemplateGenerationActionExecutor TemplateGenerationActionExecutor { get; private set; }

        public IApiRequestActionExecutor ApiRequestActionExecutor { get; private set; }

        public IFileUploadActionExecutor FileUploadActionExecutor { get; private set; }

        public StepActionFactory(ITemplateGenerationActionExecutor templateGenerationActionExecutor,
                                 IApiRequestActionExecutor apiRequestActionExecutor,
                                 IFileUploadActionExecutor fileUploadActionExecutor)
        {
            this.TemplateGenerationActionExecutor = templateGenerationActionExecutor;
            this.ApiRequestActionExecutor = apiRequestActionExecutor;
            this.FileUploadActionExecutor = fileUploadActionExecutor;
        }

        public IStepActionExecutor GetStepActionExecutor(StepActionType actionType)
        {
            switch (actionType)
            {
                case StepActionType.FileUpload:
                    return this.FileUploadActionExecutor;

                case StepActionType.HttpRequest:
                    return this.ApiRequestActionExecutor;

                case StepActionType.TemplateGeneration:
                    return this.TemplateGenerationActionExecutor;
                    
                case StepActionType.Default:
                default:
                    throw new StepActionNotFoundException("The required step action was not found");
            }
        }
    }
}
