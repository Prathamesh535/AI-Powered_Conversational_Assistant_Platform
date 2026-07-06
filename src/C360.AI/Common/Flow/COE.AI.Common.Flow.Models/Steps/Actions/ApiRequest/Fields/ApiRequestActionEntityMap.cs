using COE.AI.Flow.Models.Data;

namespace COE.AI.Flow.Models.Steps.Actions.ApiRequest.Fields
{
    public class ApiRequestActionEntityMap
    {
        public ApiRequestActionEntityMap()
        {
            this.Source = new DataSource();
            this.Target = new ApiRequestActionTargetEntity();
        }

        public DataSource Source { get; set; }

        public ApiRequestActionTargetEntity Target { get; set; }
    }
}
