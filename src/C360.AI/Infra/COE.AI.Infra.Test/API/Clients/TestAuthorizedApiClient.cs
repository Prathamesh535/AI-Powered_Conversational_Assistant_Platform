using COE.AI.Infra.API;
using COE.AI.Infra.Models.API;
using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Infra.Tests.API.Clients
{
    public class TestAuthorizedApiClient : BaseAuthorizedApiClient, ITestAuthorizedApiClient
    {
        public TestAuthorizedApiClient(string baseUrl, Dictionary<string, string> authHeaders) : base(baseUrl, authHeaders)
        {
        }
    }
}
