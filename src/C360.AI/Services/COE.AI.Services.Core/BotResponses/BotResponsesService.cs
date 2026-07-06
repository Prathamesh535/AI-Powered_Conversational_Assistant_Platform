using COE.AI.Common.Models;
using COE.AI.Common.Models.Cards;
using COE.AI.Common.Models.Constants;
using COE.AI.Infra.Contracts.Caching;
using COE.AI.Infra.Contracts.Core;
using COE.AI.Infra.Data.SQL;
using COE.AI.Infra.Models.Core;
using System;
using System.Collections.Generic;
using System.Linq;


namespace COE.AI.Services.Core.BotResponses
{
    public class BotResponsesService : BaseBotService, IBotResponsesService
    {
        private readonly string UserLocale = Locales.En_US; // This property should be initialized using the context on every request.

        private readonly string CacheKeyPrefix = "botresponses";

        private const string HistoryCacheKeyPrefix = "ChatHistory";

        public BotResponsesService(BotDBContext botDBContext, ICacheProvider cacheProvider) : base(botDBContext, cacheProvider)
        {
        }

        public BotResponse FetchResponseMessage(string key)
        {
            var response = this.DBContext.BotResponses.FirstOrDefault(res => res.Key == key);
            return response;
        }

        public BotResponse FetchCachedResponseMessage(string responseKey)
        {
            var cacheKey = $"{this.CacheKeyPrefix}:{this.UserLocale}:{responseKey}";
            return this.CacheProvider.GetAndCache(cacheKey, () => this.FetchResponseMessage(responseKey));
        }

        public List<BotResponse> FetchAllResponses()
        {
            return this.DBContext.BotResponses.ToList();
        }

        public void CacheMessageInHistory(string conversationId, C360UserData userData, Role role, string userMessage = null, BotCardAttachment cardAttachment = null, string botMessage = null, List<string> attachmentNames = null)
        {
            var cacheKey = $"{HistoryCacheKeyPrefix}:{conversationId}";
            var conversation = this.CacheProvider.Get<Conversation>(cacheKey);

            if (conversation == null)
            {
                conversation = new Conversation { ConversationId = conversationId };
            }

            ChatMessage chatMessage = new ChatMessage { Role = role.ToString() };
            if (!string.IsNullOrEmpty(userMessage))
            {
                chatMessage.Text = userMessage;
            }
            else if (cardAttachment != null)
            {
                chatMessage.Text = cardAttachment.Card.Entities?.FirstOrDefault(e => e.Key == "message" || e.Key == "text")?.Value?.ToString() ?? botMessage;
                chatMessage.Actions = cardAttachment.Card.Actions?.Select(a => a.Title)?.ToList();
            }
            else if (attachmentNames != null && attachmentNames.Any())
            {
                chatMessage.Text = "File Attachments";
                chatMessage.Actions = attachmentNames;
            }

            if (!string.IsNullOrEmpty(chatMessage.Text) || (chatMessage.Actions != null && chatMessage.Actions.Any()))
            {
                if (role == Role.User)
                {
                    chatMessage.SenderName = userData?.FullName ?? "Guest User";
                }

                conversation.UserId = userData?.Identifier;
                chatMessage.TimeStamp = DateTime.UtcNow;
                conversation.ChatHistory.Add(chatMessage);
            }

            if (conversation.ChatHistory.Any())
            {
                this.CacheProvider.AddOrUpdate(cacheKey, () => conversation, TimeSpan.FromHours(2));
            }
        }

        public void CacheObject(string cacheKeyPrefix,string conversationId, object objectToCache)
        {
            var cacheKey = $"{cacheKeyPrefix}:{conversationId}";
            this.CacheProvider.AddOrUpdate(cacheKey, () => objectToCache, TimeSpan.FromMinutes(30));

        }

        public Conversation GetCachedConversation(string conversationId)
        {
            var cacheKey = $"{HistoryCacheKeyPrefix}:{conversationId}";
            var conversation = this.CacheProvider.Get<Conversation>(cacheKey);
            return conversation;
        }

        public T GetCacheObject<T>(string cacheKeyPrefix, string conversationId)
        {
            var cacheKey = $"{cacheKeyPrefix}:{conversationId}";
            return this.CacheProvider.Get<T>(cacheKey);
        }
    }
}
