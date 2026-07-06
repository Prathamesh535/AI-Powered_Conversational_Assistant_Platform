using COE.AI.Infra.Contracts.Caching;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace COE.AI.Infra.Caching.Extensions
{
    public static class ServiceRegistrationExtensions
    {
        public static IServiceCollection AddCacheProvider(this IServiceCollection services, TimeSpan defaultTimeout, bool shouldUseRedis, string redisConnectionString, string cachePrefix = null)
        {
            services.AddMemoryCache();

            services.AddSingleton<ICacheProvider>(
                serviceProvider => new CacheFactory(
                    shouldUseRedis,
                    redisConnectionString,
                    defaultTimeout,
                    serviceProvider.GetRequiredService<IMemoryCache>()).GetCacheProvider(cachePrefix ?? string.Empty)
                );

            return services;
        }
    }
}
