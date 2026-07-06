using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps;
using COE.AI.Flow.Models.Steps.Actions.ApiRequest;

namespace COE.AI.Flow.Steps.ApiRequest.Contracts
{
    public interface IApiEntityValueMapper
    {
        void MapApiRequestEntities(ApiRequestActionConfiguration actionConfiguration, ConversationFlow conversationFlow, Step step);
    }
}
