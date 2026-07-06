using COE.AI.Common.Models;
using Microsoft.Bot.Builder;

namespace COE.AI.Infra.Contracts.Context
{
    // Contract for Conversation Context
    public interface IConversationContext : IBaseMessageContext
    {
        C360UserData UserData { get; set; }

        ConversationHistory ConversationHistory { get; set; }

        Conversation ChatData { get; set; }

        string CurrentConversationId { get; set; }

        IConversationContext BuildContext(ITurnContext turnContext);
    }
}
