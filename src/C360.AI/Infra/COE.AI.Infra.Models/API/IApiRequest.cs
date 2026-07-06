using System.Collections.Generic;

namespace COE.AI.Infra.Models.API
{
    public interface IApiRequest
    {
        List<RequestParam> QueryParams { get; set; }

        List<RequestParam> Headers { get; set; }

        string Url { get; set; }

        HttpMethod Method { get; set; }
    }

    public interface IApiRequest<T> : IApiRequest
    {
        T Body { get; set; }
    }
}
