using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace C360.AI.Bot.Core.API
{
    public class C360ProfileService
    {
        public HttpClient ApiClient { get; set; }

        public C360ProfileService(IHttpClientFactory httpClientFactory)
        {
            this.ApiClient = httpClientFactory.CreateClient(nameof(C360ProfileService));
        }

        public async Task<HttpResponseMessage> GetProfileResponse()
        {
            return await this.ApiClient.GetAsync("customers/viewProfile");
        }

        public void AddHeader(string key, string value)
        {
            this.ApiClient.DefaultRequestHeaders.Add(key, value);
        }
    }
}
