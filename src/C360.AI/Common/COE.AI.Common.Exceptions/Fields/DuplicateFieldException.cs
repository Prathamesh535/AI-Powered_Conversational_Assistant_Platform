using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Fields
{
    public class DuplicateFieldException : DuplicateEntityException
    {
        public DuplicateFieldException(string message) : base(message)
        {
        }

        public DuplicateFieldException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected DuplicateFieldException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
