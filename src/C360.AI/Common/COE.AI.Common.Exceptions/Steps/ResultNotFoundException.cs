using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Steps
{
    public class ResultNotFoundException : EntityNotFoundException
    {
        public ResultNotFoundException(string message) : base(message)
        {
        }

        public ResultNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected ResultNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
