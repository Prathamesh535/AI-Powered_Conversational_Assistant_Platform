using COE.AI.Flow.Models.Data;

namespace COE.AI.Flow.Models.Steps
{
    public class StepFieldCondition
    {
        public StepFieldCondition()
        {
            this.FieldSource = new DataSource();
        }

        public DataSource FieldSource { get; set; }

        public ComparisonType ComparisonType { get; set; }

        // NOTE: We will only support comparing values against constant values that are defined at the time of creation of the
        // step definition in the step condition. That is, the step source would be a key to a value in a data source but the
        // target will always be a constant value in the step condition.
        public FieldValueType ValueType { get; set; }

        public object? ValueToCompare { get; set; }
    }
}
