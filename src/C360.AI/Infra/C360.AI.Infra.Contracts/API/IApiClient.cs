using COE.AI.Infra.Models.API;

namespace COE.AI.Infra.Contracts.API
{
    public interface IApiClient
    {
        string BaseUrl { get; }

        ApiHeaders ApiHeaders { get; }

        void AddHeader(string key, string value);

        void SetBaseUrl(string baseUrl);

        IApiResponse Get(string url, IApiRequest request = null);

        IApiResponse<T> Get<T>(string url, IApiRequest request = null);

        IApiResponse Post(string url, object payload, IApiRequest request = null);

        IApiResponse<T> Post<T>(string url, IApiRequest<T> request = null) where T : new();

        IApiResponse<Res> Post<Req, Res>(string url, IApiRequest<Req> request = null) where Req : new();

        IApiResponse Put(string url, object payload, IApiRequest request = null);

        IApiResponse<T> Put<T>(string url, IApiRequest<T> request = null);

        IApiResponse<Res> Put<Req, Res>(string url, IApiRequest<Req> request = null);

        IApiResponse Delete(string url, IApiRequest request = null);

        IApiResponse<T> Delete<T>(string url, IApiRequest<T> request = null);
    }
}
