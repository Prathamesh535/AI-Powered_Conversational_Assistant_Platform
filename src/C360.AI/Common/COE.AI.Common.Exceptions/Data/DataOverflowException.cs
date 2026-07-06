using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Data
{
    public class DataOverflowException : FlowException
    {
        public DataOverflowException(string message) : base(message)
        {
        }

        public DataOverflowException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected DataOverflowException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
