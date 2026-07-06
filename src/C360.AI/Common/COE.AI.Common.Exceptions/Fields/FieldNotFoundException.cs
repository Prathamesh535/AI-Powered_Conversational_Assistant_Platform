using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Fields
{
    public class FieldNotFoundException : EntityNotFoundException
    {
        public FieldNotFoundException(string message) : base(message)
        {
        }

        public FieldNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected FieldNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
