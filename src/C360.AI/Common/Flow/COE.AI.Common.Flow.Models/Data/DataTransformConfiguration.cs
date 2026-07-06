using System.Collections.Generic;

namespace COE.AI.Flow.Models.Data
{
    public class DataTransformConfiguration
    {
        public DataTransformConfiguration()
        {
            this.Arguments = new List<object>();
        }

        public List<object> Arguments { get; set; }

        public FieldValueType OutputType { get; set; }

        public DataTransformOperationType Type { get; set; }
    }
}
