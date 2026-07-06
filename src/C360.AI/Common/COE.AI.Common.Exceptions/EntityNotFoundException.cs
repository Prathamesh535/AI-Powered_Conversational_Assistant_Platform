using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace COE.AI.Common.Exceptions
{
    public class EntityNotFoundException : FlowException
    {
        public EntityNotFoundException(string message) : base(message)
        {
        }

        public EntityNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected EntityNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
