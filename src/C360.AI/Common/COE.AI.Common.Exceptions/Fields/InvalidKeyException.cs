using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Fields
{
    public class InvalidKeyException : FlowException
    {
        public InvalidKeyException(string message) : base(message)
        {
        }

        public InvalidKeyException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected InvalidKeyException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
