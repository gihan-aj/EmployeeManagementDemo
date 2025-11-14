using System;
using System.Runtime.Caching;

namespace EmployeeManagement.Services.Caching
{
    public class MemoryCacheProvider : ICacheProvider
    {
        // Get the default instance of the MemoryCache
        private readonly ObjectCache _cache = MemoryCache.Default;

        public T Cached<T>(string cacheKey, Func<T> getItemCallBack) where T : class
        {
            // Try to get the item from cache
            T item = _cache.Get(cacheKey) as T;

            // If it is not in the cache
            if(item == null)
            {
                // Call the delagate function to get data from the DB
                item = getItemCallBack();

                // Create a 5-minute expiration policy
                var policy = new CacheItemPolicy
                {
                    AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(5)
                };

                _cache.Set(cacheKey, item, policy);
            }

            return item;
        }

        public T CachedLong<T>(string cachedKey, Func<T> getItemCallBack) where T : class
        {
            T item = _cache.Get(cachedKey) as T;

            if(item == null)
            {
                item = getItemCallBack();

                // Create a no expiration policy
                var policy = new CacheItemPolicy
                {
                    Priority = CacheItemPriority.NotRemovable,
                };

                _cache.Set(cachedKey, item, policy);
            }

            return item;
        }

        public void ClearCache(string cacheKey)
        {
            if (_cache.Contains(cacheKey))
            {
                _cache.Remove(cacheKey);
            }
        }
    }
}
