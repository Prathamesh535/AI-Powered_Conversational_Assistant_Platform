using COE.AI.Flow.Models;
using COE.AI.Flow.Contracts.Conversation;
using COE.AI.Infra.Contracts.Caching;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using COE.AI.Infra.Data.Contracts;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace COE.AI.Flow.Core.Conversation
{
    public class ConversationFlowDataProvider : IConversationFlowDataProvider
    {
        private ICacheProvider CacheProvider { get; set; }

        private IConfiguration Configuration { get; set; }

        private TimeSpan UserConversationTimeout { get; set; }

        private IConversationFlowDefinitionRepository FlowDefinitionRepository { get; set; }

        private IConversationFlowRepository FlowRepository { get; set; }

        public ConversationFlowDataProvider(
            ICacheProvider cacheProvider,
            IConfiguration configuration,
            IConversationFlowDefinitionRepository flowDefinitionRepository,
            IConversationFlowRepository flowRepository)
        {
            this.CacheProvider = cacheProvider;
            this.Configuration = configuration;
            this.FlowDefinitionRepository = flowDefinitionRepository;
            this.FlowRepository = flowRepository;
            this.UserConversationTimeout = TimeSpan.FromMinutes(this.Configuration.GetValue<int>("Redis:PersistenceTimeOutInMinutes"));
        }

        public ConversationFlow? GetCachedConversationFlow(string? cacheIdentifier, bool isUserCache = false)
        {
            if (string.IsNullOrEmpty(cacheIdentifier))
            {
                return null;
            }

            try
            {
                string cacheKey;
                if (isUserCache)
                {
                    cacheKey = $"{CacheKeyPrefixes.UserConversationFlow}:{cacheIdentifier}";
                }
                else
                {
                    cacheKey = $"{CacheKeyPrefixes.ConversationFlow}:{cacheIdentifier}";
                }

                ConversationFlow existingFlow = this.CacheProvider.Get<ConversationFlow>(cacheKey);
                if (existingFlow?.Steps.First(s => s.Id == existingFlow.StepIdToExecute).Type != StepType.TerminationStep)
                {
                    return existingFlow;
                }

                return null;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public void CacheConversationFlow(string? conversationId, string? userId, ConversationFlow conversationFlow)
        {
            if (string.IsNullOrEmpty(conversationId))
            {
                return;
            }

            string? cacheKey;
            conversationId = conversationId ?? conversationFlow.ConversationId ?? string.Empty;
            if (!string.IsNullOrEmpty(conversationId))
            {
                cacheKey = $"{CacheKeyPrefixes.ConversationFlow}:{conversationId}";
                this.CacheProvider.AddOrUpdate(cacheKey, () => conversationFlow);
            }

            // The user conversation is cached with much longer TTL than the default TTL.
            userId = userId ?? conversationFlow.UserId;
            if (!string.IsNullOrEmpty(userId))
            {
                cacheKey = $"{CacheKeyPrefixes.UserConversationFlow}:{userId}";
                this.CacheProvider.AddOrUpdate(cacheKey, () => conversationFlow, this.UserConversationTimeout);
            }
        }

        public void DeleteCachedConversation(string conversationId, string? userId)
        {
            string? cacheKey;
            if (!string.IsNullOrEmpty(conversationId))
            {
                cacheKey = $"{CacheKeyPrefixes.ConversationFlow}:{conversationId}";
                this.CacheProvider.Remove(cacheKey);
            }

            if (!string.IsNullOrEmpty(userId))
            {
                cacheKey = $"{CacheKeyPrefixes.UserConversationFlow}:{userId}";
                this.CacheProvider.Remove(cacheKey);
            }
        }

        public void DeleteCachedFormData(string userIdentifier)
        {
            var cacheKeyPrefix = $"{CacheKeyPrefixes.ConversationFormData}:{userIdentifier}";
            this.CacheProvider.RemoveInBulk(cacheKeyPrefix);
        }

        public async Task<ConversationFlowDefinition?> GetConversationFlowDefinition(string id)
        {
            var cacheKey = $"{CacheKeyPrefixes.ConversationFlowDefinition}:{id}";
            // Get the definition from the cache.
            var definition = this.CacheProvider.Get<ConversationFlowDefinition>(cacheKey);

            // If the cache is empty
            if (definition == null)
            {
                // Get it from the DB.
                definition = await this.FlowDefinitionRepository.GetByIdAsync(id);

                // If it exists in the DB,
                if (definition != null)
                {
                    // Cache it with a very long timespan since it need not be updated until there's an update to the flow in the DB.
                    this.CacheProvider.AddOrUpdate(cacheKey, () => definition, TimeSpan.FromDays(9999));
                }
            }

            return definition;
        }

        public async Task<ConversationFlow> SaveConversationFlow(ConversationFlow conversationFlow)
        {
            try
            {
                conversationFlow.Id = null;
                conversationFlow = await this.FlowRepository.AddAsync(conversationFlow);
                return conversationFlow;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<string>? GetUtteranceHistory(string conversationId)
        {
            if (string.IsNullOrEmpty(conversationId))
            {
                return null;
            }

            var cacheKey = $"{CacheKeyPrefixes.UtteranceHistory}:{conversationId}";
            return this.CacheProvider.Get<List<string>>(cacheKey);
        }

        public void AddUtteranceToHistory(string? conversationId, string? utterance)
        {
            if (string.IsNullOrEmpty(conversationId) || string.IsNullOrEmpty(utterance))
            {
                return;
            }

            var history = this.GetUtteranceHistory(conversationId);
            if (history == null)
            {
                history = new List<string>();
            }

            history.Add(utterance);
            var cacheKey = $"{CacheKeyPrefixes.UtteranceHistory}:{conversationId}";
            this.CacheProvider.AddOrUpdate(cacheKey, () => history, this.UserConversationTimeout);
        }

        public void ClearUtteranceHistory(string conversationId)
        {
            var cacheKey = $"{CacheKeyPrefixes.UtteranceHistory}:{conversationId}";
            this.CacheProvider.Remove(cacheKey);
        }
    }
}
