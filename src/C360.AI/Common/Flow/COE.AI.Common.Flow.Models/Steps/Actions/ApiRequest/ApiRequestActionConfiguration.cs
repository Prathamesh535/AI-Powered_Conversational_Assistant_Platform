using COE.AI.Flow.Models.Steps.Actions.ApiRequest.Fields;
using System.Collections.Generic;

namespace COE.AI.Flow.Models.Steps.Actions.ApiRequest
{
    public class ApiRequestActionConfiguration
    {
        public ApiRequestActionConfiguration()
        {
            this.Request = new Request();
            this.Response = new Response();
            this.EntityMaps = new List<ApiRequestActionEntityMap>();
        }

        public Request Request { get; set; }

        public Response Response { get; set; }

        public List<ApiRequestActionEntityMap> EntityMaps { get; set; }
    }
}
