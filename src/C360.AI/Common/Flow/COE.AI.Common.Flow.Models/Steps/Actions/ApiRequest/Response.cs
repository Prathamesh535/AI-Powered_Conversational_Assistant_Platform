using System.Collections.Generic;

namespace COE.AI.Flow.Models.Steps.Actions.ApiRequest
{
    public class Response
    {
        public Response()
        {
            this.ResponseStatuses = new List<ResponseStatus>();
        }

        // TODO: Map with a key-value pair.
        public string? Schema { get; set; }

        public List<ResponseStatus> ResponseStatuses { get; set; }
    }
}
