using COE.AI.Flow.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace COE.AI.Flow.Contracts.Intents
{
    public interface IIntentService
    {
        /// <summary>
        /// This method look for the intent using the intent name and get the result.
        /// The lookup result could have just the conversation flow definition ID or
        /// could include the step definition ID as well. If the step definition ID
        /// is present, the flow is supposed to directly go to that step.
        /// </summary>
        /// <param name="intentName">The name of the intent</param>
        /// <returns>The intent lookup result with just the matching conversation definition and a step definition if exists or an exception otherwise.</returns>
        Task<IntentLookupResult?> GetConversationFlowDefinition(string intentName);

        List<Intent> GetConversationFlowIntents(string? conversationFlowDefinitionId);

        /// <summary>
        /// Retrieves all Intents stored in sql database
        /// </summary>
        /// <returns>
        /// List of Intents
        /// </returns>
        List<Intent> GetAllIntents();
    }
}
