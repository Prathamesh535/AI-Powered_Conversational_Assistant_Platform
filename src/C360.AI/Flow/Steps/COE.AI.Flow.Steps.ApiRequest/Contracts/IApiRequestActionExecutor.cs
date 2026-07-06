using COE.AI.Flow.Contracts.Steps;
using COE.AI.Flow.Models.Steps;
using COE.AI.Flow.Models;
using COE.AI.Infra.Models.API;
using COE.AI.Flow.Models.Steps.Actions;

namespace COE.AI.Flow.Steps.ApiRequest.Contracts
{
    public interface IApiRequestActionExecutor : IStepActionExecutor
    {
        BaseApiRequest<object> GetApiRequestFromStep(ConversationFlow conversationFlow, Step step);

        ActionExecutionResult ExecuteApiRequest(BaseApiRequest<object> apiRequest);
    }
}
