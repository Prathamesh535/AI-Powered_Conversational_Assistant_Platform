using System;
using System.Runtime.Serialization;

namespace COE.AI.Common.Exceptions.Fields
{
    public class DataSourceNotFoundException : EntityNotFoundException
    {
        public DataSourceNotFoundException(string message) : base(message)
        {
        }

        public DataSourceNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected DataSourceNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
