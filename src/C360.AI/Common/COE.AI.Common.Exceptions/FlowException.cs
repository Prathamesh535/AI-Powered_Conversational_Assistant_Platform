using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions
{
    [Serializable]
    public class FlowException : Exception
    {
        public FlowException(string message) : base(message)
        {
        }

        public FlowException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected FlowException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
