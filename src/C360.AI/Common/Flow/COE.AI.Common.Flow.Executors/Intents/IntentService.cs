using COE.AI.Common.Exceptions.Conversation;
using COE.AI.Flow.Contracts.Conversation;
using COE.AI.Flow.Contracts.Intents;
using COE.AI.Flow.Models;
using COE.AI.Infra.Data.SQL;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace COE.AI.Flow.Core.Intents
{
    public class IntentService : IIntentService
    {
        public BotDBContext DBContext { get; private set; }

        private IConversationFlowDataProvider ConversationFlowDataProvider { get; set; }

        public IntentService(BotDBContext botResponsesDBContext, IConversationFlowDataProvider conversationFlowDataProvider)
        {
            this.DBContext = botResponsesDBContext;
            this.ConversationFlowDataProvider = conversationFlowDataProvider;
        }

        public List<Intent> GetAllIntents()
        {
            return this.DBContext.Intent.ToList();
        }

        public async Task<IntentLookupResult?> GetConversationFlowDefinition(string intentName)
        {
            // Get the list of intents
            // Find the required intent using the intent name
            // Find the step Definition Id using the resultant intent 
            // Create the Conversation Flow Definition
            // Find the StepDefinition from the list inside Flow Definition for the step definition id 
            // Assign that step definition as the intent lookup result's step definition
            Intent intent = this.DBContext.Intent.FirstOrDefault(intent => string.Equals(intent.Key, intentName));

            if (intent == null)
            {
                return null;
            }

            ConversationFlowDefinition? conversationFlowDefinition = await this.ConversationFlowDataProvider.GetConversationFlowDefinition(intent.ConversationFlowDefinitionId);

            if (conversationFlowDefinition == null)
            {
                throw new ConversationFlowDefinitionNotFoundException("No conversation flow was found for the given utterance");
            }

            IntentLookupResult result = new IntentLookupResult
            {
                ConversationFlowDefinition = conversationFlowDefinition,
            };

            result.StepDefinition = intent != null && !(string.IsNullOrEmpty(intent.StepDefinitionId)) ?
                conversationFlowDefinition.StepDefinitions.First(step => string.Equals(step.Id, intent.StepDefinitionId))
                :
                null;


            return result;
        }

        public List<Intent> GetConversationFlowIntents(string? conversationFlowDeifinitionId)
        {
            return this.DBContext.Intent.Where(flow => flow.ConversationFlowDefinitionId.Contains(conversationFlowDeifinitionId)).ToList();
        }

        // TODO: Implement taking only those fields which are used in a given conversation flow tree while creating a conversati
    }
}
