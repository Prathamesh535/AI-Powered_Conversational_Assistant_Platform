using System;
using System.Collections.Generic;
using System.Text;
using COE.AI.Common.Models;
using COE.AI.Infra.Data.Cosmos;
using COE.AI.Infra.Models.Azure;

namespace COE.AI.Infra.Data.Repositories
{
    public class ConversationHistoryRepository : CosmosRepository<ConversationHistory>, IConversationHistoryRepository
    {
        public ConversationHistoryRepository(CosmosConfig cosmosConfig) : base(cosmosConfig)
        {
        }
    }
}
