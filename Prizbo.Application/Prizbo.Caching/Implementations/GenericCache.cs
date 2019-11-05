using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace Prizbo.Caching
{
    public class GenericCache<TItem> : IGenericCache<TItem>
    {
        private readonly IMemoryCache MemoryCache;
        private ConcurrentDictionary<object, SemaphoreSlim> Locks;

        public GenericCache(IMemoryCache memoryCache)
        {
            MemoryCache = memoryCache;
            Locks = new ConcurrentDictionary<object, SemaphoreSlim>();
        }

        public async Task<TItem> GetOrCreate(object key, Func<Task<TItem>> createItem)
        {
            TItem cacheEntry;

            // Look for cache key.
            if (!MemoryCache.TryGetValue(key, out cacheEntry))
            {
                SemaphoreSlim mylock = Locks.GetOrAdd(key, k => new SemaphoreSlim(1, 1));

                await mylock.WaitAsync();

                try
                {
                    if (!MemoryCache.TryGetValue(key, out cacheEntry))
                    {
                        // Key not in cache, so get data.
                        cacheEntry = await createItem();

                        var cacheEntryOptions = new MemoryCacheEntryOptions()
                            .SetSize(1) //Size amount
                            .SetPriority(CacheItemPriority.Normal) //Priority on removing when reaching size limit (memory pressure)
                            .SetSlidingExpiration(TimeSpan.FromHours(24)) // Keep in cache for this time, reset time if accessed.
                            .SetAbsoluteExpiration(TimeSpan.FromHours(36)); // Remove from cache after this time, regardless of sliding expiration

                        MemoryCache.Set(key, cacheEntry, cacheEntryOptions);
                    }
                }
                finally
                {
                    mylock.Release();
                }
            }

            return cacheEntry;
        }
    }
}
