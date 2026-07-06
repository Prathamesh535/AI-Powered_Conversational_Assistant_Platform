using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Conversation
{
    public class ConversationFlowDefinitionNotFoundException : EntityNotFoundException
    {
        public ConversationFlowDefinitionNotFoundException(string message) : base(message)
        {
        }

        public ConversationFlowDefinitionNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected ConversationFlowDefinitionNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
