using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Fields
{
    public class InvalidCollectionException : InvalidDataTypeException
    {
        public InvalidCollectionException(string message) : base(message)
        {
        }

        public InvalidCollectionException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected InvalidCollectionException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
