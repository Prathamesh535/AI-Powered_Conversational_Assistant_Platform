using COE.AI.Common.Models.Infra.Persistence;
using COE.AI.Infra.Models.Azure;
using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Infra.Data.Cosmos
{
    public class NoneCollectionCosmosRepository<T> : BaseCosmosRepository<T> where T : class, IBasePersistable
    {
        public NoneCollectionCosmosRepository(CosmosConfig cosmosConfig) : base(cosmosConfig.ConnectionString, cosmosConfig.Database, cosmosConfig.NoneCollection)
        {
        }

        public NoneCollectionCosmosRepository(string account, string key, string databaseName, string collectionName) : base(account, key, databaseName, collectionName)
        {
        }
    }
}
