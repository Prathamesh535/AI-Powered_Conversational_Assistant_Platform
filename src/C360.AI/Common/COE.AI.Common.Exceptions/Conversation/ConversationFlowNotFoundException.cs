using System;
    using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Conversation
{
    public class ConversationFlowNotFoundException : EntityNotFoundException
    {
        public ConversationFlowNotFoundException(string message) : base(message)
        {
        }

        public ConversationFlowNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected ConversationFlowNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
