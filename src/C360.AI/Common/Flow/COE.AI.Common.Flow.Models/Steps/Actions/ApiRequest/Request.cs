using COE.AI.Infra.Models.API;
using System.Collections.Generic;

namespace COE.AI.Flow.Models.Steps.Actions.ApiRequest
{
    public class Request
    {
        public Request()
        {
            this.Url = string.Empty;
            this.Params = new Dictionary<string, string>();
            this.Headers = new Dictionary<string, string>();
        }

        public string Url { get; set; }

        public Dictionary<string, string> Params { get; set; }

        public Dictionary<string, string> Headers { get; set; }

        public object? Body { get; set; }

        public HttpMethod Method { get; set; }
    }
}
