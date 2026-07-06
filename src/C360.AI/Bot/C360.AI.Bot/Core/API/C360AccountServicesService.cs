using COE.AI.Common.Contracts.Core;
using COE.AI.Common.Models;
using COE.AI.Common.Models.Claims;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace C360.AI.Bot.Core.API
{
    public class C360AccountServicesService : IC360AccountServicesService
    {
        public IHttpClientFactory HttpClientFactory { get; set; }

        public IUsersService UsersService { get; }

        public HttpClient C360AccountServicesApi { get; set; }

        public C360AccountServicesService(IHttpClientFactory httpClientFactory, IUsersService usersService)
        {
            HttpClientFactory = httpClientFactory;
            UsersService = usersService;
            C360AccountServicesApi = this.HttpClientFactory.CreateClient(nameof(IC360AccountServicesService));
        }

        public async Task<ClaimSummary> GetClaimsSummary(string conversationId, string claimNumber)
        {
            try
            {
                this.AddHeaders(conversationId);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }
            var response = await this.C360AccountServicesApi.GetAsync("claimsSummary");
            var claimSummaries = response.Content.ReadAsAsync<ClaimSummaryResponse>()?.Result?.Payload;
            var claimSummary = claimSummaries.Where(c => c.Id.Split('_').Last().ToLower() == (claimNumber ?? string.Empty).ToLower()).FirstOrDefault();
            return claimSummary;
        }

        private void AddHeaders(string conversationId)
        {
            var userData = this.UsersService.GetUser(conversationId);
            this.C360AccountServicesApi.DefaultRequestHeaders.Add("Authorization", $"Bearer ${userData.AccessToken}");
            this.C360AccountServicesApi.DefaultRequestHeaders.Add("accesstoken", userData.AccessToken);
            this.C360AccountServicesApi.DefaultRequestHeaders.Add("authid", userData.AuthId);
            this.C360AccountServicesApi.DefaultRequestHeaders.Add("customerid", userData.CustomerId);
            this.C360AccountServicesApi.DefaultRequestHeaders.Add("usertype", "customer");
            this.C360AccountServicesApi.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", "3d0934c2c0b741dc91b70118a3cd4705");
        }
    }
}
