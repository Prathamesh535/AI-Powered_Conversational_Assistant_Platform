using COE.AI.Common.Models.Infra.Persistence;
using COE.AI.Infra.Models.Azure;

namespace COE.AI.Infra.Data.Cosmos
{
    public class CosmosRepository<T> : BaseCosmosRepository<T> where T : class, IBasePersistable
    {
        public CosmosRepository(CosmosConfig cosmosConfig) : base(cosmosConfig.ConnectionString, cosmosConfig.Database, cosmosConfig.Collection)
        {
        }

        public CosmosRepository(string account, string key, string databaseName, string collectionName) : base(account, key, databaseName, collectionName)
        {
        }
    }
}
