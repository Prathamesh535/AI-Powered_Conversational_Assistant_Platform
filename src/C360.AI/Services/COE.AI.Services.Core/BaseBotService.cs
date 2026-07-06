using COE.AI.Infra.Contracts.Caching;
using COE.AI.Infra.Data.SQL;

namespace COE.AI.Services.Core
{
    public class BaseBotService
    {
        public BotDBContext DBContext { get; private set; }

        public ICacheProvider CacheProvider { get; private set; }

        public BaseBotService(BotDBContext dBContext, ICacheProvider cacheProvider)
        {
            DBContext = dBContext;
            CacheProvider = cacheProvider;
        }
    }
}
