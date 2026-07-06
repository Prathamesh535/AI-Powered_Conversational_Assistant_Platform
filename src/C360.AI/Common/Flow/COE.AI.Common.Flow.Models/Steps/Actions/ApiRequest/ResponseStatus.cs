using System.Net;

namespace COE.AI.Flow.Models.Steps.Actions.ApiRequest
{
    public class ResponseStatus
    {
        public HttpStatusCode StatusCode { get; set; }

        public string Message { get; set; }
    }
}
