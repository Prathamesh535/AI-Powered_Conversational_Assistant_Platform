using COE.AI.Common.Models;
using COE.AI.Infra.Data.Cosmos;
using COE.AI.Infra.Models.Azure;
using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Infra.Data.Repositories
{
    public class NoneIntentChatDataRepository : NoneCollectionCosmosRepository<Conversation>, INoneIntentChatDataRepository
    {
        public NoneIntentChatDataRepository(CosmosConfig cosmosConfig) : base(cosmosConfig)
        {
        }
    }
}
