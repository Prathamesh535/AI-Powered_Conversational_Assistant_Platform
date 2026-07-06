using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Fields
{
    public class InvalidDataTypeComparisonException : FlowException
    {
        public InvalidDataTypeComparisonException(string message) : base(message)
        {
        }

        public InvalidDataTypeComparisonException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected InvalidDataTypeComparisonException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
