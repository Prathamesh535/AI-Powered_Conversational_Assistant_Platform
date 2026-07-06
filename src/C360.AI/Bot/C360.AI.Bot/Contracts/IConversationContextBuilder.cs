using COE.AI.Infra.Contracts.Context;
using Microsoft.Bot.Builder;

namespace C360.AI.Bot.Contracts
{
    public interface IConversationContextBuilder
    {
        IConversationContext Build(ITurnContext turnContext);
    }
}
