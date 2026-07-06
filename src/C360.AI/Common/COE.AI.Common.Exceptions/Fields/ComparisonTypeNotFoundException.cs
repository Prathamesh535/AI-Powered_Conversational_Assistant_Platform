using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Fields
{
    public class ComparisonTypeNotFoundException : EntityNotFoundException
    {
        public ComparisonTypeNotFoundException(string message) : base(message)
        {
        }

        public ComparisonTypeNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected ComparisonTypeNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
