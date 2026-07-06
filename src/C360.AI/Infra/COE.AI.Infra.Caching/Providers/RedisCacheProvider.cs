using COE.AI.Infra.Contracts.Caching;
using Newtonsoft.Json;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;

namespace COE.AI.Infra.Caching.Providers
{
    public class RedisCacheProvider : ICacheProvider
    {
        private string KeyPrefix { get; set; }

        private TimeSpan DefaultTimeOut { get; set; }

        private ConnectionMultiplexer ConnectionMultiplexer { get; set; }

        public RedisCacheProvider(IDatabase cache, ConnectionMultiplexer connectionMultiplexer, string keyPrefix, TimeSpan defaultTimeOut)
        {
            this.Cache = cache;
            this.KeyPrefix = keyPrefix;
            this.DefaultTimeOut = defaultTimeOut;
            this.ConnectionMultiplexer = connectionMultiplexer;
        }

        string BuildKey(string cachedKey)
        {
            if (string.IsNullOrWhiteSpace(KeyPrefix))
                return cachedKey;

            return $"{KeyPrefix}:{cachedKey}";
        }

        private IDatabase Cache { get; set; }

        public T Get<T>(string cacheKey)
        {
            cacheKey = BuildKey(cacheKey);
            return this.GetWithoutBuildingKey<T>(cacheKey);
        }

        public T GetAndCache<T>(string cacheKey, Func<T> dataLoader, TimeSpan timeout)
        {
            var data = this.Get<T>(cacheKey);
            if (data == null)
            {
                data = dataLoader();
                this.AddOrUpdate(cacheKey, data, timeout);
            }

            return data;
        }

        public T GetAndCache<T>(string cacheKey, Func<T> dataLoader)
        {
            var data = this.Get<T>(cacheKey);
            if (data == null)
            {
                data = dataLoader();
                this.AddOrUpdate(cacheKey, data, this.DefaultTimeOut);
            }

            return data;
        }

        public IEnumerable<T> GetInBulk<T>(string keyPrefix)
        {
            var keyPatternPrefix = BuildKey(keyPrefix);
            var items = new List<T>();
            foreach (var endpoint in this.ConnectionMultiplexer.GetEndPoints())
            {
                var redisServer = this.ConnectionMultiplexer.GetServer(endpoint);
                if (redisServer != null)
                {
                    var keys = redisServer.Keys(this.Cache.Database, keyPatternPrefix + "*").ToArray();

                    foreach (var key in keys)
                    {
                        var cacheItem = this.GetWithoutBuildingKey<T>(key);
                        items.Add(cacheItem);
                    }
                }
            }

            return items;
        }

        public void Remove(string cacheKey)
        {
            cacheKey = BuildKey(cacheKey);
            this.Cache.KeyDelete(cacheKey);
        }

        public void AddOrUpdate<T>(string cacheKey, Func<T> dataLoader, TimeSpan timeout)
        {
            var items = dataLoader();
            this.AddOrUpdate(cacheKey, items, timeout);
        }

        public void AddOrUpdate<T>(string cacheKey, Func<T> dataLoader)
        {
            var items = dataLoader();
            this.AddOrUpdate(cacheKey, items, this.DefaultTimeOut);
        }

        public void RemoveInBulk(string keyPrefix)
        {
            var keyPatternPrefix = BuildKey(keyPrefix);
            foreach (var endpoint in this.ConnectionMultiplexer.GetEndPoints())
            {
                var redisServer = this.ConnectionMultiplexer.GetServer(endpoint);
                if (redisServer != null)
                {
                    var keys = redisServer.Keys(this.Cache.Database, keyPatternPrefix + "*").ToArray();
                    this.Cache.KeyDelete(keys);
                }
            }
        }

        public void RemoveAll()
        {
            this.RemoveInBulk(string.Empty);
        }

        private void AddOrUpdate(string cacheKey, object data, TimeSpan? timeOut = null)
        {
            if (data != null && cacheKey != null)
            {
                cacheKey = BuildKey(cacheKey);
                var value = JsonConvert.SerializeObject(data);
                this.Cache.StringSet(cacheKey, value, timeOut != null && timeOut >= TimeSpan.Zero ? timeOut : this.DefaultTimeOut);
            }
        }

        private T GetWithoutBuildingKey<T>(string cacheKey)
        {
            var redisValue = this.Cache.StringGet(cacheKey);
            return redisValue.HasValue ? JsonConvert.DeserializeObject<T>(redisValue, new JsonSerializerSettings() { DateParseHandling = DateParseHandling.None, NullValueHandling = NullValueHandling.Ignore }) : default(T);
        }
    }
}
