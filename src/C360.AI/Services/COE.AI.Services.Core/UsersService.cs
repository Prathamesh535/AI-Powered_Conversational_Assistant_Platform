using COE.AI.Common.Contracts.Core;
using COE.AI.Common.Models;
using COE.AI.Common.Models.Constants;
using COE.AI.Infra.Contracts.Caching;

namespace COE.AI.Services.Core
{
    public class UsersService : IUsersService
    {
        protected ICacheProvider CacheProvider { get; }

        private string _cacheKeyPrefix = CacheKeyConstants.UserDataKeyPrefix;

        public UsersService(ICacheProvider cacheProvider)
        {
            CacheProvider = cacheProvider;
        }

        public C360UserData GetUser(string conversationId)
        {
            var cacheKey = $"{_cacheKeyPrefix}:{conversationId}";
            return CacheProvider.Get<C360UserData>(cacheKey);
        }

        public void SaveUserData(string conversationId, C360UserData userData)
        {
            var cacheKey = $"{_cacheKeyPrefix}:{conversationId}";
            CacheProvider.AddOrUpdate(cacheKey, () => userData);
        }
    }
}
