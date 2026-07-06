using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace COE.AI.Common.Exceptions.Steps
{
    public class StepNotFoundException : EntityNotFoundException
    {
        public StepNotFoundException(string message) : base(message)
        {
        }

        public StepNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected StepNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
