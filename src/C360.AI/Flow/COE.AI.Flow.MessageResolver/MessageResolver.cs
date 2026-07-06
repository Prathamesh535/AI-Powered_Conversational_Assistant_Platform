using COE.AI.Flow.Contracts.Conversation;
using COE.AI.Infra.Contracts.LUIS;
using Microsoft.Bot.Builder;
using System.Threading;
using System.Threading.Tasks;

namespace COE.AI.Flow.MessageResolution.Contracts
{
    public class MessageResolver : IMessageResolver
    {
        private IConversationFlowService ConversationFlowService { get; set; }

        private IConversationFlowExecutor ConversationFlowExecutor { get; set; }

        private IEntityExtractor EntityExtractor { get; set; }

        public async Task ResolveMessage(ITurnContext turnContext, CancellationToken cancellationToken)
        {
            // Use the LUIS Extractor to get the intent and entities
            var result = await this.EntityExtractor.GetLuisResult(turnContext, cancellationToken);

            var entities = result.Entities;

            var convoId = turnContext.Activity.Conversation.Id;

            var intent = result.Intent;

            var flow = this.ConversationFlowService.GetConversationFlow(convoId);

            // TODO: Map user input and initial from the turn context and replace nulls.

            if (flow == null)
            {
                flow = this.ConversationFlowService.CreateConversationFlow(convoId, intent, null);
            }

            this.ConversationFlowExecutor.ContinueConversation(flow, entities, intent, null);
        }
    }
}
