using System.Collections.Generic;

namespace COE.AI.Infra.Models.API
{
    public class BaseApiRequest<T> : BaseApiRequest, IApiRequest<T> where T : new()
    {
        public BaseApiRequest()
        {
        }

        public T Body { get; set; }
    }

    public class BaseApiRequest : IApiRequest
    {
        public BaseApiRequest()
        {
            this.QueryParams = new List<RequestParam>();
            this.Headers = new List<RequestParam>();
        }

        public HttpMethod Method { get; set; }

        public string Url { get; set; }

        public List<RequestParam> QueryParams { get; set; }

        public List<RequestParam> Headers { get; set; }
    }
}
