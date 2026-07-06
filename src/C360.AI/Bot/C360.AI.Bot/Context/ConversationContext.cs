using COE.AI.Common.Models;
using COE.AI.Infra.Contracts.Context;
using Microsoft.Bot.Builder;
using System.Collections.Generic;

namespace C360.AI.Bot.Context
{
    // Model for structuring conversation data
    public class ConversationContext : IConversationContext
    {
        public Dictionary<string, object> ContextProps { get; set; }

        public string CurrentConversationId { get; set; }

        public C360UserData UserData { get; set; }

        public ConversationHistory ConversationHistory { get; set; }

        public Conversation ChatData { get; set; }

        private ConversationContextBuilder ContextBuilder { get; set; }

        public ConversationContext(ConversationContextBuilder messageContextBuilder)
        {
            this.ContextBuilder = messageContextBuilder;
        }

        public IConversationContext BuildContext(ITurnContext turnContext)
        {
            return this.ContextBuilder.Build(turnContext);
        }
    }
}
