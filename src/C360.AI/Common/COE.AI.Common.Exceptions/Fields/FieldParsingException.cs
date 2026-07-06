using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Fields
{
    public class FieldParsingException : FlowException
    {
        public FieldParsingException(string message) : base(message)
        {
        }

        public FieldParsingException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected FieldParsingException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
