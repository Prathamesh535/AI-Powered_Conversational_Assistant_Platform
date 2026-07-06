using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions
{
    public class EntityAlreadyExistsException : FlowException
    {
        public EntityAlreadyExistsException(string message) : base(message)
        {
        }

        public EntityAlreadyExistsException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected EntityAlreadyExistsException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
