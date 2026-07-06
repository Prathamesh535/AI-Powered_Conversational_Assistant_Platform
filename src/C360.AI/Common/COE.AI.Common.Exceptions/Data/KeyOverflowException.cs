using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Data
{
    public class KeyOverflowException : FlowException
    {
        public KeyOverflowException(string message) : base(message)
        {
        }

        public KeyOverflowException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected KeyOverflowException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
