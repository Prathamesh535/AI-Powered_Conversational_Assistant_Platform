using Microsoft.Azure.Cosmos;

namespace COE.AI.Infra.Data.Cosmos
{
    public class CosmosRepositoryContext
    {
        public CosmosRepositoryContext(CosmosClient cosmosClient, string databaseName, string collectionName)
        {
            Client = cosmosClient;
            Container = Client.GetContainer(databaseName, collectionName);
        }

        public CosmosClient Client { get; }

        public Container Container { get; }
    }
}
