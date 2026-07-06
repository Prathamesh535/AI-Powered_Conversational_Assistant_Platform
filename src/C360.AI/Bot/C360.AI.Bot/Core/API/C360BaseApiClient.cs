using COE.AI.Common.Contracts.Core;
using COE.AI.Common.Models;
using COE.AI.Common.Models.Constants;
using COE.AI.Infra.API;

namespace C360.AI.Bot.Core.API
{
    public abstract class C360BaseApiClient : BaseApiClient, IC360BaseApiClient
    {
        public C360BaseApiClient(string baseUrl) : base(baseUrl)
        {
        }

        public void BuildApiHeaders(C360UserData userData)
        {
            this.ApiHeaders.Add(C360ApiConstants.AccessToken, userData.AccessToken);
            this.ApiHeaders.Add(C360ApiConstants.AuthId, userData.AuthId);
            this.ApiHeaders.Add(C360ApiConstants.CustomerId, userData.CustomerId);
            this.ApiHeaders.Add(C360ApiConstants.UserType, userData.UserType);
        }
    }
}
