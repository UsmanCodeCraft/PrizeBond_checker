using Microsoft.Extensions.Caching.Memory;
using Prizbo.Entities;
using System.Collections.Generic;

namespace Prizbo.Caching
{
    public class PrizeBondEnumerableCache : GenericCache<IEnumerable<PrizeBond>>, IPrizeBondEnumerableCache
    {
        public PrizeBondEnumerableCache(IMemoryCache memoryCache): base(memoryCache)
        {

        }
    }
}
