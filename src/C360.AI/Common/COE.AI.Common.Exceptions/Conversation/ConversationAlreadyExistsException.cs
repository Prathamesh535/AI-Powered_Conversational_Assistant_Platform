using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Conversation
{
    public class ConversationAlreadyExistsException : EntityAlreadyExistsException
    {
        public ConversationAlreadyExistsException(string message) : base(message)
        {
        }

        public ConversationAlreadyExistsException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected ConversationAlreadyExistsException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
