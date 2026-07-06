using COE.AI.Common.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace C360.AI.Bot.Core.API
{
    public class C360ClaimService : IC360ClaimService
    {
        public IHttpClientFactory HttpClientFactory { get; set; }

        public HttpClient C360ClaimApi { get; set; }

        public C360ClaimService(IHttpClientFactory httpClientFactory)
        {
            HttpClientFactory = httpClientFactory;
            C360ClaimApi = this.HttpClientFactory.CreateClient(nameof(IC360ClaimService));
        }
        public List<object> GetClaims()
        {
            throw new NotImplementedException();
        }

        public async Task<ClaimResponse> SubmitClaim(ClaimRequest request)
        {
            var response = await this.C360ClaimApi.PostAsJsonAsync("request/submitRequest", request);
            return await response.Content.ReadAsAsync<ClaimResponse>();
        }

        public async Task<UploadClaimFormResponse> UploadClaimForm(UploadClaimFormRequest request)
        {
            using var form = new MultipartFormDataContent();
            using var fileContent = new ByteArrayContent(request.File);
            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("multipart/form-data");
            form.Add(fileContent, "file", request.FileName);
            form.Add(new StringContent(request.ContainerName), "containerName");
            form.Add(new StringContent(request.FileName), "fileName");
            var response = await this.C360ClaimApi.PostAsync($"uploadImage?containerName=submit-claim-motor&fileName={request.FileName}", form);
            return await response.Content.ReadAsAsync<UploadClaimFormResponse>();
        }
    }
}
