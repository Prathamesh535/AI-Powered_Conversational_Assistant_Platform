using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Fields
{
    public class ValueTypeNotFoundException : EntityNotFoundException
    {
        public ValueTypeNotFoundException(string message) : base(message)
        {
        }

        public ValueTypeNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected ValueTypeNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
