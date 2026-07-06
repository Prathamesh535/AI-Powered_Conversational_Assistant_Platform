using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Caching
{
    public class InvalidCacheKeyException : FlowException
    {
        public InvalidCacheKeyException(string message) : base(message)
        {
        }

        public InvalidCacheKeyException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected InvalidCacheKeyException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
