using COE.AI.Common.Models;
using COE.AI.Common.Models.Cards;
using COE.AI.Infra.Models.Core;
using System.Collections.Generic;

namespace COE.AI.Infra.Contracts.Core
{
    public interface IBotResponsesService
    {
        /// <summary>
        /// Fetches bot response from the sql database using the key
        /// </summary>
        /// <param name="key"></param>
        /// <returns>
        /// BotResponse object from which the text can be extracted and used
        /// </returns>
        BotResponse FetchResponseMessage(string key);

        /// <summary>
        /// Retrieves cached bot response for faster access
        /// </summary>
        /// <param name="responseKey"></param>
        /// <returns>
        /// BotResponse object from which the text can be extracted and used
        /// </returns>
        BotResponse FetchCachedResponseMessage(string responseKey);

        /// <summary>
        /// Fetches all bot responses from sql database
        /// </summary>
        /// <returns>
        /// BotResponse object from which the text ca  be extracted and used
        /// </returns>
        List<BotResponse> FetchAllResponses();

        /// <summary>
        /// Caches individual conversation
        /// </summary>
        /// <param name="conversationId"></param>
        /// <param name="userData"></param>
        /// <param name="role"></param>
        /// <param name="userMessage"></param>
        /// <param name="botAnswer"></param>
        /// <param name="attachmentNames"></param>
        void CacheMessageInHistory(string conversationId, C360UserData userData, Role role, string userMessage = null, BotCardAttachment cardAttachment = null, string botMessage = null, List<string> attachmentNames = null);

        /// <summary>
        /// Caches any custom object
        /// </summary>
        /// <param name="cacheKeyPrefix"></param>
        /// <param name="conversationId"></param>
        /// <param name="objectToCache"></param>
        void CacheObject(string cacheKeyPrefix, string conversationId, object objectToCache);

        /// <summary>
        /// Retrieves cached conversation using conversationId as key
        /// </summary>
        /// <param name="conversationId"></param>
        /// <returns></returns>
        Conversation GetCachedConversation(string conversationId);

        /// <summary>
        /// Retrieves cached object using a key
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cacheKeyPrefix"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        T GetCacheObject<T>(string cacheKeyPrefix, string key);
    }
}
