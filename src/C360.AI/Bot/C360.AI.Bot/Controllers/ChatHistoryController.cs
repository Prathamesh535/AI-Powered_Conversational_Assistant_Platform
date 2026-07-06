using COE.AI.Common.Models;
using COE.AI.Infra.Contracts.Context;
using COE.AI.Infra.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace C360.AI.Bot.Controllers
{
    [Route("api/chat-history")]
    [ApiController]
    // Chat History is saved to Cosmos DB once the user ends the conversation in chat widget
    public class ChatHistoryController : ControllerBase
    {
        public IConversationContext ConversationContext { get; set; }
        public IChatDataRepository ChatDataRepository { get; set; }
        public ChatHistoryController(IConversationContext conversationalContext, IChatDataRepository chatDataRepository)
        {
            this.ConversationContext = conversationalContext;
            this.ChatDataRepository = chatDataRepository;
        }

        [HttpPost("save")]
        public async Task<bool> SaveChatHistoryAsync(Conversation chat)
        {
            try
            {
                if (await ChatDataRepository.GetCount(x => x.ConversationId == chat.ConversationId) == 0)
                {
                    var result = await ChatDataRepository.AddAsync(chat);
                    return (result != null && !string.IsNullOrEmpty(result.Id));
                }
                else
                {
                    var existingChatHistory = await ChatDataRepository.GetItemsByQuery($"Select * from c where c.conversationId='{chat.ConversationId}'");
                    Conversation chatHistory = (Conversation)existingChatHistory[0];
                    chatHistory.ChatHistory=chat.ChatHistory;
                    var result=await ChatDataRepository.UpdateAsync(chatHistory);
                    return (result != null && !string.IsNullOrEmpty(result.Id));
                }
            }
            catch (Exception)
            {

            }
            return false;
        }
    }
}
