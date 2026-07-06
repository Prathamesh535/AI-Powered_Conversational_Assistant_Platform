using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace COE.AI.Flow.Contracts.Conversation
{
    public interface IConversationFlowManager
    {
        /// <summary>
        /// Processes the user context data to execute a step in the conversation flow and intitiates the next step in sequence
        /// </summary>
        /// <param name="conversationId"></param>
        /// <param name="conversationFlow"></param>
        /// <param name="entities"></param>
        /// <param name="intentName"></param>
        /// <param name="userInput"></param>
        /// <param name="initialData"></param>
        /// <param name="userIdentifier"></param>
        /// <returns>
        /// ConversationResult that gives status of the on going step inside the conversation flow
        /// </returns>
        ConversationResult ContinueConversation(string conversationId, ConversationFlow conversationFlow, Dictionary<string, string> entities, string intentName, object? userInput, object? initialData, string? userIdentifier);
        // Call the field mapper to map all the entities to conversation data, whose values are empty using the entity names as the keys.
        // Get the conversation flow from the cache
        // Then get the last executed step ID -> which could be the step that is currently waiting for user input


        /// <summary>
        /// Creates a conversation flow from conversation flow definition using the intent.
        /// Internally calls the CreateConversationFlow method. This method performs extra
        /// operations like adding the conversation flow to the cache, etc.
        /// 
        /// Intent is an optional parameter to this method.
        /// </summary>
        /// <param name="conversationId"></param>
        /// <param name="userIdentifier"></param>
        /// <param name="intent"></param>
        /// <param name="initialData"></param>
        /// <returns>
        /// Conversation Flow related to the intent.
        /// </returns>
        Task<ConversationFlow?> CreateConversationFlowFromIntent(string conversationId, string? userIdentifier, string intent, object initialData);

        /// <summary>
        /// Creates a conversation flow object from the given conversation flow definition
        /// and other parameters.
        /// </summary>
        /// <param name="conversationId"></param>
        /// <param name="userIdentifier"></param>
        /// <param name="flowDefinition"></param>
        /// <param name="initialData"></param>
        /// <param name="firstStepDefinition"></param>
        /// <param name="intent"></param>
        /// <returns></returns>
        ConversationFlow CreateConversationFlow(string conversationId, string? userIdentifier, ConversationFlowDefinition flowDefinition, object initialData, StepDefinition? firstStepDefinition = null, string? intent = null);


        /// <summary>
        /// Retrieves the pre initiation step from conversation flow and maps the required data to it before the conversation flow gets
        /// initiated.
        /// </summary>
        /// <param name="conversationFlow"></param>
        /// <param name="intent"></param>
        void MapPreInitiationStep(ConversationFlow conversationFlow);
    }
}
