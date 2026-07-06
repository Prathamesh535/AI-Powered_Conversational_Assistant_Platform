using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Fields
{
    /// <summary>
    /// This is basically the same as System.InvalidCastException, except with more meaningful and user-friendly messages.
    /// </summary>
    public class InvalidDataCastException : FlowException
    {
        public InvalidDataCastException(string message) : base(message)
        {
        }

        public InvalidDataCastException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected InvalidDataCastException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
