using COE.AI.Flow.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace COE.AI.Flow.Contracts.Conversation
{
    public interface IConversationFlowDataProvider
    {
        /// <summary>
        /// Retrieves cached conversation flow from cache using the cache identifier
        /// </summary>
        /// <param name="cacheIdentifier"></param>
        /// <param name="isUserCache"></param>
        /// <returns>
        /// The cached conversationFlow
        /// </returns>
        ConversationFlow? GetCachedConversationFlow(string? cacheIdentifier, bool isUserCache = false);

        /// <summary>
        /// The conversation flow definition with the given ID. The flow definition is
        /// fetched from the cache and if the cache is empty, it's fetched from the database.
        /// </summary>
        /// <param name="id">The ID of the conversation flow definition</param>
        /// <returns>The conversation flow definition with the given ID if it exists, null otherwise.</returns>
        Task<ConversationFlowDefinition?> GetConversationFlowDefinition(string id);

        /// <summary>
        /// Creates a new conversation flow in the database.
        /// </summary>
        /// <param name="conversationFlow">The conversation flow to save.</param>
        /// <returns>The saved conversation flow.</returns>
        Task<ConversationFlow> SaveConversationFlow(ConversationFlow conversationFlow);

        /// <summary>
        /// Stores conversation flow into cache and assigns a retrieval key to it
        /// </summary>
        /// <param name="conversationId"></param>
        /// <param name="userId"></param>
        /// <param name="conversationFlow"></param>
        void CacheConversationFlow(string? conversationId, string? userId, ConversationFlow conversationFlow);

        /// <summary>
        /// If present, deletes the conversation flow from cache
        /// </summary>
        /// <param name="conversationId"></param>
        /// <param name="userId"></param>
        void DeleteCachedConversation(string conversationId, string? userId);

        /// <summary>
        /// If present, deletes the form data from cache
        /// </summary>
        /// <param name="userIdentifier"></param>
        void DeleteCachedFormData(string userIdentifier);

        /// <summary>
        /// Gets the utterance history of the given conversation from the cache.
        /// </summary>
        /// <param name="conversationId">The conversation's identifier</param>
        /// <returns>
        /// The user's utterance history as a list
        /// </returns>
        List<string>? GetUtteranceHistory(string conversationId);

        /// <summary>
        /// Adds the given utterance to the cache against the conversation's ID.
        /// </summary>
        /// <param name="conversationId">The conversation's identifier</param>
        /// <param name="utterance">The utterance given by the user</param>
        void AddUtteranceToHistory(string? conversationId, string? utterance);

        /// <summary>
        /// Clears the conversation's utterance history.
        /// </summary>
        /// <param name="conversationId">The conversation's identifier</param>
        void ClearUtteranceHistory(string conversationId);
    }
}
