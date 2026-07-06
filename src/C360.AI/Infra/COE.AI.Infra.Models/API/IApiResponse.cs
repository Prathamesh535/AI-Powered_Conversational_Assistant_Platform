using System.Net;

namespace COE.AI.Infra.Models.API
{
    public interface IApiResponse
    {
        bool IsSuccess { get; set; }

        HttpStatusCode StatusCode { get; set; }

        string Error { get; set; }
    }

    public interface IApiResponse<T> : IApiResponse
    {
        T Content { get; set; }
    }
}
