using COE.AI.Flow.Models.Data;

namespace COE.AI.Flow.Models.Steps
{
    public class StepDataMap
    {
        public StepDataMap()
        {
            this.Source = new DataSource();
            this.Target = new DataTarget();
        }

        public DataSource Source { get; set; }

        public DataTarget Target { get; set; }

        public bool IsComplete { get; set; }

        public bool MapOnlyOnNotNull { get; set; }

        public DataMapType Type { get; set; }
    }
}
