using COE.AI.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Common.Contracts.Core
{
    public interface IConversationHistoryService
    {
        ConversationHistory GetConversationHistory(string conversationId, string userId);

        void SaveHistory(string conversationId, string userId, ConversationHistory history);

        void AddTranscript(string conversationId, string userId, Message message, bool isNoneIntent = false);
    }
}
