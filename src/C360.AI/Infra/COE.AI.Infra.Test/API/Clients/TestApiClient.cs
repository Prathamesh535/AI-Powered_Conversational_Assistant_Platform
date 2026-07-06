using COE.AI.Infra.API;

namespace COE.AI.Infra.Tests.API.Clients
{
    public class TestApiClient : BaseApiClient, ITestApiClient
    {
        public TestApiClient(string baseUrl) : base(baseUrl)
        {
        }
    }
}
