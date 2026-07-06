using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Steps
{
    public class ConditionEvaluationTypeNotFoundException : EntityNotFoundException
    {
        public ConditionEvaluationTypeNotFoundException(string message) : base(message)
        {
        }

        public ConditionEvaluationTypeNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected ConditionEvaluationTypeNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
