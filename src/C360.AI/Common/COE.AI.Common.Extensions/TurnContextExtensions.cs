using COE.AI.Infra.Contracts.Context;
using Microsoft.Bot.Builder;

namespace COE.AI.Common.Extensions
{
    public static class TurnContextExtensions
    {
        public static string ConversationId(this ITurnContext turnContext)
        {
            return turnContext?.Activity?.Conversation?.Id;
        }

        public static IConversationContext GetConversationContext(this ITurnContext turnContext)
        {
            var conversationContext = turnContext.TurnState.Get<IConversationContext>();
            return conversationContext;
        }
    }
}
