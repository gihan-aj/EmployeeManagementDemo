using System;

namespace EmployeeManagement.Services.Caching
{
    public interface ICacheProvider
    {
        /// <summary>
        /// Caches a generic result up to 5 minutes.
        /// </summary>
        /// <typeparam name="T">Type of the cached object</typeparam>
        /// <param name="cacheKey">Unique name for the cached item</param>
        /// <param name="getItemCallBack">Delegate to get the data if it is NOT in the cache.</param>
        /// <returns></returns>
        T Cached<T>(string cacheKey, Func<T> getItemCallBack) where T : class;

        /// <summary>
        /// Caches a generic result unitil the cache is removed.
        /// </summary>
        /// <typeparam name="T">Type of the cached object</typeparam>
        /// <param name="cacheKey">Unique name for the cached item</param>
        /// <param name="getItemCallBack">Delegate to get the data if it is NOT in the cache.</param>
        /// <returns></returns>
        T CachedLong<T>(string cacheKey, Func<T> getItemCallBack) where T : class;

        // A way to clear the cache
        void ClearCache(string cacheKey);
    }
}
