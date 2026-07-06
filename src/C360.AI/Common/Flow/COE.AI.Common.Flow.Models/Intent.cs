using System;

namespace COE.AI.Flow.Models
{
    public class Intent
    {
        public Intent()
        {
            this.Id = Guid.NewGuid().ToString("N");
        }

        public string Id { get; set; }

        /// <summary>
        /// The unique name of the intent as defined in the natural language
        /// understanding and processing service.
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// An intent could be bound to a conversation flow definition. This ID is of the flow
        /// linked to the current intent.
        /// </summary>
        public string ConversationFlowDefinitionId { get; set; }
    
        /// <summary>
        /// This represents the step definition to jump to in case this intent is triggered.
        /// If this values is null, the conversation definition ID will be used instead.
        /// </summary>
        public string? StepDefinitionId { get; set; }
    }
}
