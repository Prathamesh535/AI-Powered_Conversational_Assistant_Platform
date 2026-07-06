using System;

namespace COE.AI.Common.Models
{
    public class NoneIntents
    {
        public int Id { get; set; }

        public string ConversationId { get; set; }

        public string NoneIntentQuestion { get; set; }

        public DateTime NoneIntentTimeStamp { get; set; }

        public string UserChatHistory { get; set; }

        public string UserName { get; set; }

        public string SentimentLabel { get; set; }

        public double? SentimentScore { get; set; }
    }
}
