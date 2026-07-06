using System;
using System.Collections.Generic;

namespace COE.AI.Infra.Contracts.Caching
{
    public interface ICacheProvider
    {
        T Get<T>(string cacheKey);

        T GetAndCache<T>(string cacheKey, Func<T> dataLoader);

        T GetAndCache<T>(string cacheKey, Func<T> dataLoader, TimeSpan timeout);

        IEnumerable<T> GetInBulk<T>(string keyPatternPrefix);

        void AddOrUpdate<T>(string cacheKey, Func<T> dataLoader);

        void AddOrUpdate<T>(string cacheKey, Func<T> dataLoader, TimeSpan timeout);

        void Remove(string cacheKey);

        void RemoveInBulk(string keyPatternPrefix);

        void RemoveAll();
    }
}
