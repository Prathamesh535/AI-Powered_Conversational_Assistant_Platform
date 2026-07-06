using COE.AI.Flow.Models;
using COE.AI.Infra.Data.Contracts;
using COE.AI.Infra.Data.Cosmos;
using COE.AI.Infra.Models.Azure;
using System.Threading.Tasks;

namespace COE.AI.Flow.Repository
{
    public class ConversationFlowRepository : CosmosRepository<ConversationFlow>, IConversationFlowRepository
    {
        public ConversationFlowRepository(CosmosConfig cosmosConfig) : base(cosmosConfig)
        {
        }

        public async override Task<ConversationFlow> GetByIdAsync(string id, string? partitionKey = null)
        {
            partitionKey = nameof(ConversationFlow);
            return await base.GetByIdAsync(id, partitionKey);
        }
    }
}
