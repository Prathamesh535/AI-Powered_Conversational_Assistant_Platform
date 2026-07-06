using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions
{
    public class DuplicateEntityException : FlowException
    {
        public DuplicateEntityException(string message) : base(message)
        {
        }

        public DuplicateEntityException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected DuplicateEntityException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
