using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Steps
{
    public class StepActionNotFoundException : EntityNotFoundException
    {
        public StepActionNotFoundException(string message) : base(message)
        {
        }

        public StepActionNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected StepActionNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
