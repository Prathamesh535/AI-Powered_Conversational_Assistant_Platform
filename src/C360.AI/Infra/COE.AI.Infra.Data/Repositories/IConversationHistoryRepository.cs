using System;
using System.Collections.Generic;
using System.Text;
using COE.AI.Common.Models;
using COE.AI.Infra.Data.Cosmos;

namespace COE.AI.Infra.Data.Repositories
{
    public interface IConversationHistoryRepository : IRepository<ConversationHistory>
    {
    }
}
