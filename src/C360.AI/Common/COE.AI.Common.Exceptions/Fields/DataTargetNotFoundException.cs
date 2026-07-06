using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Fields
{
    public class DataTargetNotFoundException : EntityNotFoundException
    {
        public DataTargetNotFoundException(string message) : base(message)
        {
        }

        public DataTargetNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected DataTargetNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
