using System;

namespace COE.AI.Infra.Contracts.Caching
{
    public interface ICacheFactory
    {
        ICacheProvider GetCacheProvider(string keyPrefix = "");

        ICacheProvider GetCacheProvider(bool isRedisEnabled, string cacheConnectionString, TimeSpan defaultTimeout, string keyPrefix = "");
    }
}
