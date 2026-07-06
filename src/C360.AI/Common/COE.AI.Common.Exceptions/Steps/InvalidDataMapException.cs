using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Steps
{
    public class InvalidDataMapException : FlowException
    {
        public InvalidDataMapException(string message) : base(message)
        {
        }

        public InvalidDataMapException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected InvalidDataMapException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
