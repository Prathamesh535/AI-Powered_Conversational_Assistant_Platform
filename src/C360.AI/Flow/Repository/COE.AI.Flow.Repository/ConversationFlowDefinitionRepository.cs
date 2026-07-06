using COE.AI.Flow.Models;
using COE.AI.Infra.Data.Contracts;
using COE.AI.Infra.Data.Cosmos;
using COE.AI.Infra.Models.Azure;
using System.Threading.Tasks;

namespace COE.AI.Flow.Repository
{
    public class ConversationFlowDefinitionRepository : CosmosRepository<ConversationFlowDefinition>, IConversationFlowDefinitionRepository
    {
        public ConversationFlowDefinitionRepository(CosmosConfig cosmosConfig) : base(cosmosConfig)
        {
        }

        public async override Task<ConversationFlowDefinition> GetByIdAsync(string id, string? partitionKey = null)
        {
            partitionKey = nameof(ConversationFlowDefinition);
            return await base.GetByIdAsync(id, partitionKey);
        }
    }
}
