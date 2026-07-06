using COE.AI.Common.Contracts.Core;
using COE.AI.Common.Models;
using COE.AI.Common.Models.Constants;
using COE.AI.Infra.Contracts.Caching;
using System;
using System.Collections.Generic;
using System.Linq;

namespace COE.AI.Services.Core
{
    public class ConversationHistoryService : IConversationHistoryService
    {
        protected ICacheProvider CacheProvider { get; }

        private string _historyKeyPrefix = CacheKeyConstants.ConversationHistoryKeyPrefix;

        private string _userHistoryKeyPrefifx = CacheKeyConstants.UserConversationHistoryKeyPrefifx;

        public ConversationHistoryService(ICacheProvider cacheProvider)
        {
            CacheProvider = cacheProvider;
        }

        public ConversationHistory GetConversationHistory(string conversationId, string userId)
        {
            var cacheKey = string.Empty;

            if (!string.IsNullOrEmpty(userId))
            {
                cacheKey = $"{_userHistoryKeyPrefifx}:{userId}";
            }
            else if (!string.IsNullOrEmpty(conversationId))
            {
                cacheKey = $"{_historyKeyPrefix}:{conversationId}";
            }

            var history = this.CacheProvider.Get<ConversationHistory>(cacheKey);
            return history;
        }

        public void SaveHistory(string conversationId, string userId, ConversationHistory history)
        {
            var cacheKey = string.Empty;

            if (!string.IsNullOrEmpty(userId))
            {
                cacheKey = $"{_userHistoryKeyPrefifx}:{userId}";
            }
            else if (!string.IsNullOrEmpty(conversationId))
            {
                cacheKey = $"{_historyKeyPrefix}:{conversationId}";
            }

            this.CacheProvider.AddOrUpdate(cacheKey, () => history);
        }

        public void AddTranscript(string conversationId, string userId, Message message, bool isNoneIntent = false)
        {
            if (string.IsNullOrEmpty(conversationId))
            {
                throw new InvalidOperationException("Cannot add transcript without a conversation ID");
            }

            var cacheKey = string.Empty;
            string keyToDelete = null;
            ConversationHistory cachedHistory = null;

            if (!string.IsNullOrEmpty(userId))
            {
                // If the userId is not null, check the cache for the item with userId as the key.
                cacheKey = $"{_userHistoryKeyPrefifx}:{userId}";
                cachedHistory = this.CacheProvider.Get<ConversationHistory>(cacheKey);

                if (cachedHistory == null)
                {
                    // If the cache entry with the userId is null, get the item with conversationId as the key.
                    var conversationCacheKey = $"{_historyKeyPrefix}:{conversationId}";

                    cachedHistory = this.CacheProvider.Get<ConversationHistory>(conversationCacheKey);

                    if (cachedHistory != null)
                    {
                        // Update the customerId on the chat history object to the given userId
                        cachedHistory.CustomerId = userId;
                        cachedHistory = this.AddTranscriptToHistory(cachedHistory, conversationId, message, isNoneIntent);

                        // Add the conversationCacheKey to delete as it's no longer required
                        // since the history is migrated to the item with userID as the key.
                        keyToDelete = conversationCacheKey;
                    }
                }
                else
                {
                    // If cached history is found with the given userId as the key, update the same cache item.
                    cachedHistory = this.AddTranscriptToHistory(cachedHistory, conversationId, message, isNoneIntent);
                }
            }
            else if (!string.IsNullOrEmpty(conversationId))
            {
                // If the user Id is null, check with conversationId as the key
                cacheKey = $"{_historyKeyPrefix}:{conversationId}";
                cachedHistory = this.CacheProvider.Get<ConversationHistory>(cacheKey);

                // Update the cache conversationId key item
                cachedHistory = this.AddTranscriptToHistory(cachedHistory, conversationId, message, isNoneIntent);
            }

            this.CacheProvider.AddOrUpdate(cacheKey, () => cachedHistory);

            // If the key marked for deletion is not null, delete the entry with the key.
            if (!string.IsNullOrEmpty(keyToDelete))
            {
                this.CacheProvider.Remove(keyToDelete);
            }
        }

        private ConversationHistory AddTranscriptToHistory(ConversationHistory conversationHistory, string conversationId, Message message, bool isNoneIntent = false)
        {
            var doesTranscriptExist = conversationHistory.Transcripts?.Any(t => t.ConversationId == conversationId) ?? false;

            if (!doesTranscriptExist)
            {
                conversationHistory.Transcripts.Add(new Transcript
                {
                    ConversationId = conversationId,
                    StartTime = DateTime.UtcNow,
                    IsNoneIntent = isNoneIntent,
                    Messages = new List<Message> { message }
                });
            }
            else
            {
                foreach (var transcript in conversationHistory.Transcripts)
                {
                    if (transcript.ConversationId == conversationId)
                    {
                        transcript.Messages.Add(message);
                        break;
                    }
                }
            }

            return conversationHistory;
        }
    }
}
