using System.Net;

namespace COE.AI.Infra.Models.API
{
    public class BaseApiResponse : IApiResponse
    {
        public bool IsSuccess { get; set; }

        public HttpStatusCode StatusCode { get; set; }

        public string Error { get; set; }
    }

    public class BaseApiResponse<T> : IApiResponse<T>
    {
        public T Content { get; set; }

        public bool IsSuccess { get; set; }

        public HttpStatusCode StatusCode { get; set; }

        public string Error { get; set; }
    }
}
