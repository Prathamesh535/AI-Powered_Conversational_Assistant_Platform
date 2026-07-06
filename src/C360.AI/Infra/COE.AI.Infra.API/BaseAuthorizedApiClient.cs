using COE.AI.Infra.Models.API;
using System.Collections.Generic;

namespace COE.AI.Infra.API
{
    public abstract class BaseAuthorizedApiClient : BaseApiClient
    {
        protected BaseAuthorizedApiClient(string baseUrl, Dictionary<string, string> authHeaders) : base(baseUrl)
        {
            if (this.ApiHeaders == null)
            {
                this.ApiHeaders = new ApiHeaders();
            }

            foreach (var header in authHeaders)
            {
                this.ApiHeaders.Add(header.Key, header.Value);
            }
        }
    }
}
