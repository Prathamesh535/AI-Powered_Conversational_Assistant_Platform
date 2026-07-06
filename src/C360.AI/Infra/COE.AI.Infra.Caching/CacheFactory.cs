using COE.AI.Infra.Caching.Providers;
using COE.AI.Infra.Contracts.Caching;
using Microsoft.Extensions.Caching.Memory;
using StackExchange.Redis;
using System;

namespace COE.AI.Infra.Caching
{
    public class CacheFactory : ICacheFactory
    {
        public bool IsRedisEnabled { get; set; }

        public string CacheConnectionString { get; set; }

        public TimeSpan DefaultTimeout { get; set; }

        private static ConnectionMultiplexer _redisConnection { get; set; }

        private IMemoryCache MemoryCache { get; set; }

        public CacheFactory(bool isRedisEnabled, string cacheConnectionString, TimeSpan defaultTimeout, IMemoryCache memoryCache)
        {
            this.IsRedisEnabled = isRedisEnabled;
            this.CacheConnectionString = cacheConnectionString;
            this.DefaultTimeout = defaultTimeout;
            this.MemoryCache = memoryCache;
        }

        public ICacheProvider GetCacheProvider(string keyPrefix = "")
        {
            return this.GetCacheProvider(this.IsRedisEnabled, this.CacheConnectionString, this.DefaultTimeout, keyPrefix);
        }

        public ICacheProvider GetCacheProvider(bool isRedisEnabled, string cacheConnectionString, TimeSpan defaultTimeout, string keyPrefix = "")
        {
            if (isRedisEnabled && !string.IsNullOrEmpty(cacheConnectionString))
            {
                if (CacheFactory._redisConnection != null && CacheFactory._redisConnection.IsConnected)
                {
                    var redisCache = new RedisCacheProvider(CacheFactory._redisConnection.GetDatabase(), CacheFactory._redisConnection, keyPrefix, defaultTimeout);
                    return redisCache;
                }

                CacheFactory._redisConnection = ConnectionMultiplexer.Connect(cacheConnectionString);
                if (CacheFactory._redisConnection.IsConnected)
                {
                    // Return the redis cache provider.
                    var redisCache = new RedisCacheProvider(CacheFactory._redisConnection.GetDatabase(), CacheFactory._redisConnection, keyPrefix, defaultTimeout);
                    return redisCache;
                }
            }

            // Return the object cache provider.
            return new ObjectCacheProvider(keyPrefix, defaultTimeout, this.MemoryCache);
        }
    }
}
