using COE.AI.Infra.Contracts.Caching;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace COE.AI.Infra.Caching.Providers
{
    public class ObjectCacheProvider : ICacheProvider
    {
        private string KeyPrefix { get; set; }

        private TimeSpan DefaultTimeOut { get; set; }

        private IMemoryCache Cache { get; set; }

        public ObjectCacheProvider(string keyPrefix, TimeSpan defaultTimeOut, IMemoryCache memoryCache)
        {
            this.KeyPrefix = keyPrefix;
            this.DefaultTimeOut = defaultTimeOut;
            this.Cache = memoryCache;
        }

        string BuildKey(string cacheKey)
        {
            if (string.IsNullOrWhiteSpace(KeyPrefix))
            {
                return cacheKey;
            }

            return $"{KeyPrefix}:{cacheKey}";
        }

        public T Get<T>(string cacheKey)
        {
            cacheKey = BuildKey(cacheKey);
            return this.Cache.Get<T>(cacheKey);
        }

        public T GetAndCache<T>(string cacheKey, Func<T> dataLoader)
        {
            return this.GetAndCache<T>(cacheKey, dataLoader, this.DefaultTimeOut);
        }

        public T GetAndCache<T>(string cacheKey, Func<T> dataLoader, TimeSpan timeout)
        {
            var items = this.Get<T>(cacheKey);
            if (items == null)
            {
                items = dataLoader();
                this.AddOrUpdate(cacheKey, items, timeout);
            }

            return items;
        }

        public IEnumerable<T> GetInBulk<T>(string keyPatternPrefix)
        {
            var cache = typeof(MemoryCache).GetProperty("EntriesCollection", BindingFlags.NonPublic | BindingFlags.Instance);
            var cacheProperties = cache.GetValue(this.Cache) as ICollection;
            var keys = new List<string>();
            if (cacheProperties != null)
            {
                foreach (var prop in cacheProperties)
                {
                    var keyProperty = prop.GetType().GetProperty("Key");
                    var val = keyProperty.GetValue(prop);
                    keys.Add(val.ToString());
                }
            }

            var items = new List<T>();

            foreach (var key in keys)
            {
                if (key.StartsWith(BuildKey(keyPatternPrefix)))
                {
                    var item = this.Cache.Get<T>(key);
                    items.Add(item);
                }
            }

            return items;
        }

        public void Remove(string cacheKey)
        {
            cacheKey = BuildKey(cacheKey);
            if (this.Cache.TryGetValue(cacheKey, out _))
            {
                this.Cache.Remove(cacheKey);
            }
        }

        public void RemoveAll()
        {
            this.RemoveInBulk(string.Empty);
        }

        public void AddOrUpdate<T>(string cacheKey, Func<T> dataLoader)
        {
            var items = dataLoader();
            this.AddOrUpdate(cacheKey, items, this.DefaultTimeOut);
        }

        public void AddOrUpdate<T>(string cacheKey, Func<T> dataLoader, TimeSpan timeout)
        {
            var items = dataLoader();
            this.AddOrUpdate(cacheKey, items, timeout);
        }

        public void RemoveInBulk(string keyPatternPrefix)
        {
            var cache = typeof(MemoryCache).GetProperty("EntriesCollection", BindingFlags.NonPublic | BindingFlags.Instance);
            var cacheProperties = cache.GetValue(this.Cache) as ICollection;
            var keys = new List<string>();
            if (cacheProperties != null)
            {
                foreach (var prop in cacheProperties)
                {
                    var keyProperty = prop.GetType().GetProperty("Key");
                    var val = keyProperty.GetValue(prop);
                    keys.Add(val.ToString());
                }
            }

            foreach (var key in keys)
            {
                if (key.StartsWith(BuildKey(keyPatternPrefix)))
                {
                    this.Cache.Remove(key);
                }
            }
        }

        private void AddOrUpdate(string cacheKey, object data, TimeSpan timeout)
        {
            cacheKey = BuildKey(cacheKey);

            if (data != null && cacheKey != null)
            {
                var expirationTime = DateTime.Now + timeout;

                if (!this.Cache.TryGetValue(cacheKey, out _))
                {
                    this.Cache.CreateEntry(cacheKey);
                }

                this.Cache.Set(cacheKey, data, expirationTime);
            }
        }
    }
}
