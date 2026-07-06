using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Fields
{
    public class DataEvaluationException : FlowException
    {
        public DataEvaluationException(string message) : base(message)
        {
        }

        public DataEvaluationException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected DataEvaluationException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
