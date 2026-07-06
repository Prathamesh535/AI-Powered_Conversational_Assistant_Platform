using COE.AI.Common.Models.Infra.Persistence;
using System;
using System.Collections.Generic;

namespace COE.AI.Common.Models
{
    public class Conversation : IBasePersistable
    {
        public Conversation()
        {
            this.ChatHistory = new List<ChatMessage>();
        }

        public string ConversationId { get; set; }

        public string UserId { get; set; }

        public List<ChatMessage> ChatHistory { get; set; }

        public string Type => "UserChatHistory";

        public string NoneIntentQuestion { get; set; }

        public DateTime NoneIntentTimeStamp { get; set; }

        public string Id { get; set; }
    }
}
